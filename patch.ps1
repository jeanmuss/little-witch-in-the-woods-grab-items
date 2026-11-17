param([string]$Managed,[string]$Output,[string]$Package)
$ErrorActionPreference='Stop'
$resolver=[Mono.Cecil.DefaultAssemblyResolver]::new();$resolver.AddSearchDirectory($Managed);$resolver.AddSearchDirectory($PSScriptRoot)
$rp=[Mono.Cecil.ReaderParameters]::new();$rp.AssemblyResolver=$resolver
$a=[Mono.Cecil.AssemblyDefinition]::ReadAssembly((Join-Path $Managed 'Assembly-CSharp.dll'),$rp)
$b=[Mono.Cecil.AssemblyDefinition]::ReadAssembly((Join-Path $Package 'WitchGrab.Core.dll'),$rp)
$entry=($b.MainModule.Types|Where-Object FullName -eq 'WitchGrab.Panel').Methods|Where-Object Name -eq 'Install'
$target=($a.MainModule.Types|Where-Object FullName -eq 'SunnySideUp.Generated.InventoryBaking.BakedBuilders_0').Methods|Where-Object Name -eq 'Register'
if(!$entry -or !$target){throw 'Bootstrap target unavailable'}
$before=$target.Body.Instructions.Count
$il=$target.Body.GetILProcessor();$il.InsertBefore($target.Body.Instructions[0],$il.Create([Mono.Cecil.Cil.OpCodes]::Call,$a.MainModule.ImportReference($entry)))
$a.Write((Join-Path $Output 'Assembly-CSharp.dll'));$a.Dispose();$b.Dispose()
$check=[Mono.Cecil.AssemblyDefinition]::ReadAssembly((Join-Path $Output 'Assembly-CSharp.dll'),$rp)
$m=($check.MainModule.Types|Where-Object FullName -eq 'SunnySideUp.Generated.InventoryBaking.BakedBuilders_0').Methods|Where-Object Name -eq 'Register'
if($m.Body.Instructions.Count -ne $before+1 -or $m.Body.Instructions[0].Operand.FullName -ne 'System.Void WitchGrab.Panel::Install()'){throw 'Bootstrap verification failed'}
$check.Dispose();'Bootstrap verified'


