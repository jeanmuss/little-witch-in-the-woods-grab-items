param([string]$Managed,[string]$Output,[string]$Package)
$ErrorActionPreference='Stop'
$name='SunnySideUp.NodeCanvas.CustomTasks.dll'
$source = Join-Path $Managed $name
$game=[Mono.Cecil.AssemblyDefinition]::ReadAssembly($source)
$core=[Mono.Cecil.AssemblyDefinition]::ReadAssembly("$Package/WitchGrab.Core.dll")
$types='MoveAndPlayAnimationByIMoveInput','MoveAndPlayMultiAnimationByIMoveInput'
try {
    $hook=$core.MainModule.GetType('WitchGrab.MovementSpeed').Methods | Where-Object Name -eq 'ScaleManualInput'
    if(!$hook){throw 'Missing manual movement hook'}
    $import=$game.MainModule.ImportReference($hook)
    foreach($type in $types){
        $method=$game.MainModule.GetType("SunnySideUp.NodeCanvas.$type").Methods | Where-Object Name -eq 'OnExecute'
        $body=$method.Body.Instructions
        $ctor=@($body|Where-Object {$_.OpCode.Name -eq 'newobj' -and $_.Operand.DeclaringType.FullName -eq 'SunnySideUp.MoveCommand'})
        $agent=@($body|Where-Object {$_.Operand -is [Mono.Cecil.MethodReference] -and $_.Operand.Name -eq 'get_agent'})
        $setter=@($body|Where-Object {$_.Operand -is [Mono.Cecil.MethodReference] -and $_.Operand.FullName -eq 'System.Void SunnySideUp.FixedUpdateMover::SetValues(System.Single)'})
        if($ctor.Count -ne 1 -or $agent.Count -ne 1 -or $setter.Count -ne 1 -or $ctor[0].Previous.Operand.Name -ne 'get_value'){
            throw "Unexpected movement IL for $type"
        }
        # The speed is already on the stack. Add the same actor that receives the native movement command.
        $il=$method.Body.GetILProcessor()
        $il.InsertBefore($ctor[0],$il.Create([Mono.Cecil.Cil.OpCodes]::Ldarg_0))
        $il.InsertBefore($ctor[0],$il.Create($agent[0].OpCode,$agent[0].Operand))
        $il.InsertBefore($ctor[0],$il.Create([Mono.Cecil.Cil.OpCodes]::Call,$import))
    }
    $game.Write("$Output/$name")
}finally{$core.Dispose();$game.Dispose()}
$check=[Mono.Cecil.AssemblyDefinition]::ReadAssembly("$Output/$name")
try {
    foreach($type in $types){
        $body=($check.MainModule.GetType("SunnySideUp.NodeCanvas.$type").Methods | Where-Object Name -eq 'OnExecute').Body.Instructions
        $hook=@($body|Where-Object {$_.Operand -is [Mono.Cecil.MethodReference] -and $_.Operand.Name -eq 'ScaleManualInput'})
        $branch=$body|Where-Object {$_.OpCode.Name -eq 'brfalse.s' -and $_.Previous.Operand.Name -eq 'op_Equality'}
        if($hook.Count -ne 1 -or $hook[0].Next.Operand.DeclaringType.FullName -ne 'SunnySideUp.MoveCommand' -or
            !$branch -or $branch.Operand.Offset -le $hook[0].Offset){throw "Verification failed for $type"}
    }
}finally{$check.Dispose()}
'Verified multiplier only in the alternate input-movement branch.'
