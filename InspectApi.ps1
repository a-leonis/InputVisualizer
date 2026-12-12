# Load the assembly and handle loader exceptions
$dllPath = "C:\Users\Kacey\.nuget\packages\nvgsharp\0.6.3\lib\netstandard2.0\NvgSharp.dll"
$asm = [System.Reflection.Assembly]::LoadFrom($dllPath)

if ($asm -ne $null) {
    Write-Host "=== Assembly loaded successfully ==="
    Write-Host "Assembly full name: $($asm.FullName)"
    Write-Host "LoaderExceptions:"
    foreach ($le in $asm.GetLoaderExceptions()) {
        Write-Host "  - $($le.Message)"
    }
    
    try {
        $types = $asm.GetTypes()
        Write-Host "=== Types count: $($types.Length) ==="
        
        foreach ($t in $types) {
            Write-Host "--- Type: $($t.Name) ---"
            Write-Host "  FullName: $($t.FullName)"
            
            try {
                $instMethods = $t.GetMethods('Public, Instance')
                Write-Host "  Public Instance methods ($($instMethods.Length)):"
                foreach ($m in $instMethods) {
                    Write-Host "    -> $($m.Name)"
                    foreach ($p in $m.GetParameters()) {
                        Write-Host "       Param: $($p.Name) type=$($p.ParameterType)"
                    }
                }
            } catch {
                Write-Host "  Error getting instance methods"
            }
            
            try {
                $statMethods = $t.GetMethods('Public, Static')
                Write-Host "  Public Static methods ($($statMethods.Length)):"
                foreach ($m in $statMethods) {
                    Write-Host "    -> $($m.Name)"
                    foreach ($p in $m.GetParameters()) {
                        Write-Host "       Param: $($p.Name) type=$($p.ParameterType)"
                    }
                }
            } catch {
                Write-Host "  Error getting static methods"
            }
            
            # Check for NvgContext specifically
            if ($t.Name -eq "NvgContext" -or $t.FullName -match "NvgContext") {
                Write-Host "  *** NvgContext found! ***"
            }
            Write-Host ""
        }
    } catch {
        Write-Host "Error getting types: $_"
    }
} else {
    Write-Host "Failed to load assembly"
}