param([string]$Managed,[string]$Output,[string]$Package)
$ErrorActionPreference='Stop'
$name='SunnySideUp.Core.Movement.dll'
$resolver=[Mono.Cecil.DefaultAssemblyResolver]::new()
$resolver.AddSearchDirectory($Managed)
$reader=[Mono.Cecil.ReaderParameters]::new()
$reader.AssemblyResolver=$resolver
$game=[Mono.Cecil.AssemblyDefinition]::ReadAssembly("$Managed/$name",$reader)
$mod=[Mono.Cecil.AssemblyDefinition]::ReadAssembly("$Package/WitchGrab.Core.dll",$reader)
$type=$game.MainModule.GetType('SunnySideUp.FixedUpdateMover')
$method=$type.Methods|Where-Object Name -eq FixedUpdate
$speed=@($method.Body.Instructions|Where-Object {$_.OpCode.Name -eq 'ldfld' -and $_.Operand.Name -eq '_speed'})
if($speed.Count -ne 1){throw 'Unexpected movement IL'}
$direction=$type.Fields|Where-Object Name -eq '_getDirectionFromElsewhere'
$scale=$mod.MainModule.GetType('WitchGrab.MovementSpeed').Methods|Where-Object Name -eq Scale
$il=$method.Body.GetILProcessor()
$next=$speed[0].Next
$il.InsertBefore($next,$il.Create([Mono.Cecil.Cil.OpCodes]::Ldarg_0))
$il.InsertBefore($next,$il.Create([Mono.Cecil.Cil.OpCodes]::Ldarg_0))
$il.InsertBefore($next,$il.Create([Mono.Cecil.Cil.OpCodes]::Ldfld,$direction))
$il.InsertBefore($next,$il.Create([Mono.Cecil.Cil.OpCodes]::Call,$game.MainModule.ImportReference($scale)))
$game.Write("$Output/$name")
$game.Dispose()
$mod.Dispose()
$check=[Mono.Cecil.AssemblyDefinition]::ReadAssembly("$Output/$name",$reader)
$call=@(($check.MainModule.GetType('SunnySideUp.FixedUpdateMover').Methods|Where-Object Name -eq FixedUpdate).Body.Instructions|Where-Object {$_.OpCode.Name -eq 'call' -and $_.Operand.FullName -match 'WitchGrab.MovementSpeed::Scale'})
if($call.Count -ne 1){throw 'Speed patch verification failed'}
$check.Dispose()
'Verified player movement hook'


