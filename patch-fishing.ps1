param([string]$Managed,[string]$Output,[string]$Package)
$ErrorActionPreference = 'Stop'
$name = 'SunnySideUp.UI.Tool.dll'
$tool = [Mono.Cecil.AssemblyDefinition]::ReadAssembly("$managed/$name")
$core = [Mono.Cecil.AssemblyDefinition]::ReadAssembly("$Package/WitchGrab.Core.dll")
$mash = [Mono.Cecil.AssemblyDefinition]::ReadAssembly("$managed/SunnySideUp.Mashing.dll")
try {
    $type = $tool.MainModule.GetType('SunnySideUp.FishingButtonMashingController')
    $method = $type.Methods | Where-Object Name -eq 'StartButtonMashingGame'
    $field = $type.Fields | Where-Object Name -eq '_buttonMashingController'
    $returns = @($method.Body.Instructions | Where-Object {$_.OpCode.Name -eq 'ret'})
    if ($returns.Count -ne 1 -or $returns[0].Previous.OpCode.Name -ne 'stfld' -or
        $returns[0].Previous.Operand.Name -ne '_buttonMashingCoroutine') {
        throw 'Unexpected fishing method. The native coroutine must be assigned before completing it.'
    }
    $enabled = $core.MainModule.GetType('WitchGrab.Panel').Methods | Where-Object Name -eq 'get_EasyFishingEnabled'
    $success = $mash.MainModule.GetType('SunnySideUp.ButtonMashingController').Methods | Where-Object Name -eq 'InvokeMashingSuccessEvent'
    if (!$enabled -or !$success -or !$field) { throw 'Missing fishing hook members' }
    $il = $method.Body.GetILProcessor()
    $ret = $returns[0]
    $op = [Mono.Cecil.Cil.OpCodes]
    $il.InsertBefore($ret, $il.Create($op::Call, $tool.MainModule.ImportReference($enabled)))
    $il.InsertBefore($ret, $il.Create($op::Brfalse, $ret))
    $il.InsertBefore($ret, $il.Create($op::Ldarg_0))
    $il.InsertBefore($ret, $il.Create($op::Ldfld, $field))
    $il.InsertBefore($ret, $il.Create($op::Callvirt, $tool.MainModule.ImportReference($success)))
    $tool.Write("$Output/$name")
}
finally { $tool.Dispose(); $core.Dispose(); $mash.Dispose() }
$check = [Mono.Cecil.AssemblyDefinition]::ReadAssembly("$Output/$name")
try {
    $method = $check.MainModule.GetType('SunnySideUp.FishingButtonMashingController').Methods | Where-Object Name -eq 'StartButtonMashingGame'
    $tail = @($method.Body.Instructions) | Select-Object -Last 7
    if ($tail[0].Operand.Name -ne '_buttonMashingCoroutine' -or
        $tail[1].Operand.Name -ne 'get_EasyFishingEnabled' -or
        $tail[2].Operand.Offset -ne $tail[6].Offset -or
        $tail[5].Operand.Name -ne 'InvokeMashingSuccessEvent' -or $tail[6].OpCode.Name -ne 'ret') {
        throw 'Fishing hook verification failed'
    }
    'Verified conditional native fishing completion'
}
finally { $check.Dispose() }
