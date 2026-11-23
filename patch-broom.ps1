param([string]$Managed,[string]$Output,[string]$Package)
$ErrorActionPreference='Stop'
$original = Join-Path $Managed 'SunnySideUp.Vehicle.dll'
$vehicle=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($original)
$core=[Mono.Cecil.AssemblyDefinition]::ReadAssembly("$Package/WitchGrab.Core.dll")
try {
    $type=$vehicle.MainModule.GetType('SunnySideUp.BroomstickBase')
    $rider=$type.Fields | Where-Object Name -eq '_driverRigidbody'
    $scale=$core.MainModule.GetType('WitchGrab.MovementSpeed').Methods | Where-Object Name -eq 'ScaleBroom'
    if (!$rider -or !$scale) {throw 'Missing movement member'}
    $method=$vehicle.MainModule.ImportReference($scale)
    foreach($name in 'get__normalSpeed','get__boostSpeed'){
        $getter=$type.Methods | Where-Object Name -eq $name
        $returns=@($getter.Body.Instructions | Where-Object {$_.OpCode.Name -eq 'ret'})
        if($returns.Count -ne 1){throw "Unexpected $name body"}
        $il=$getter.Body.GetILProcessor()
        $ret=$returns[0]
        $il.InsertBefore($ret,$il.Create([Mono.Cecil.Cil.OpCodes]::Ldarg_0))
        $il.InsertBefore($ret,$il.Create([Mono.Cecil.Cil.OpCodes]::Ldfld,$rider))
        $il.InsertBefore($ret,$il.Create([Mono.Cecil.Cil.OpCodes]::Call,$method))
    }
    $vehicle.Write("$Output/SunnySideUp.Vehicle.dll")
}
finally {$core.Dispose();$vehicle.Dispose()}
$check=[Mono.Cecil.AssemblyDefinition]::ReadAssembly("$Output/SunnySideUp.Vehicle.dll")
try {
    foreach($name in 'get__normalSpeed','get__boostSpeed'){
        $getter=$check.MainModule.GetType('SunnySideUp.BroomstickBase').Methods | Where-Object Name -eq $name
        if(@($getter.Body.Instructions|Where-Object {$_.Operand.FullName -match 'WitchGrab.MovementSpeed::ScaleBroom'}).Count -ne 1){throw "Verification failed for $name"}
    }
}
finally {$check.Dispose()}
