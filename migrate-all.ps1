# Script para crear migraciones en todos los módulos
# Uso: .\migrate-all.ps1 [NombreMigracion]
# Ejemplo: .\migrate-all.ps1 "InitialMigration"

param(
    [Parameter(Mandatory=$true)]
    [string]$MigrationName
)

$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Script de Migraciones Generales" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Verificar si la aplicación está ejecutándose
$runningProcesses = Get-Process | Where-Object { 
    $_.ProcessName -eq "ECommerce.Host"
} -ErrorAction SilentlyContinue

if ($runningProcesses) {
    Write-Host "⚠ ADVERTENCIA: La aplicación ECommerce.Host está ejecutándose" -ForegroundColor Yellow
    Write-Host "  Esto puede causar errores al crear migraciones (archivos bloqueados)." -ForegroundColor Yellow
    Write-Host "  Procesos encontrados:" -ForegroundColor Yellow
    $runningProcesses | ForEach-Object { 
        Write-Host "    - $($_.ProcessName) (PID: $($_.Id))" -ForegroundColor Yellow 
    }
    Write-Host ""
    Write-Host "  Recomendación: Detén la aplicación antes de continuar." -ForegroundColor Yellow
    Write-Host "  ¿Deseas continuar de todos modos? (S/N): " -ForegroundColor Yellow -NoNewline
    $response = Read-Host
    if ($response -ne "S" -and $response -ne "s" -and $response -ne "Y" -and $response -ne "y") {
        Write-Host "  Script cancelado por el usuario." -ForegroundColor Gray
        exit 0
    }
    Write-Host ""
}

# Obtener la ruta del script y determinar la raíz del proyecto
$scriptPath = $PSScriptRoot
if (-not $scriptPath) {
    $scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
}

# La raíz del proyecto es donde está el script
$projectRoot = $scriptPath

# Obtener la ruta del proyecto host (startup project)
# Buscar en ambas ubicaciones posibles
$hostProjectPath1 = Join-Path $projectRoot "ECommerce\ECommerce.Host.csproj"
$hostProjectPath2 = Join-Path $projectRoot "Modules\ECommerce\ECommerce.Host.csproj"
$hostProjectPath3 = Join-Path $projectRoot "Modules\ECommerce.Host\ECommerce.Host.csproj"

$startupProject = $null
if (Test-Path $hostProjectPath1) {
    $startupProject = Resolve-Path $hostProjectPath1 -ErrorAction SilentlyContinue
} elseif (Test-Path $hostProjectPath2) {
    $startupProject = Resolve-Path $hostProjectPath2 -ErrorAction SilentlyContinue
} elseif (Test-Path $hostProjectPath3) {
    $startupProject = Resolve-Path $hostProjectPath3 -ErrorAction SilentlyContinue
} else {
    # Buscar recursivamente
    $found = Get-ChildItem -Path $projectRoot -Recurse -Filter "ECommerce.Host.csproj" -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($found) {
        $startupProject = $found.FullName
    }
}

if (-not $startupProject) {
    Write-Host "Error: No se encontró el proyecto host ECommerce.Host.csproj" -ForegroundColor Red
    Write-Host "Buscado en:" -ForegroundColor Yellow
    Write-Host "  - $hostProjectPath1" -ForegroundColor Yellow
    Write-Host "  - $hostProjectPath2" -ForegroundColor Yellow
    Write-Host "  - $hostProjectPath3" -ForegroundColor Yellow
    Write-Host "Buscando desde: $projectRoot" -ForegroundColor Yellow
    exit 1
}

Write-Host "Proyecto Startup: $startupProject" -ForegroundColor Green
Write-Host ""

# Nota: No es necesario compilar el startup project para crear migraciones
# Solo necesitamos que los proyectos de los módulos estén compilados
Write-Host "ℹ Nota: El proyecto startup se usará como referencia, pero no necesita compilarse" -ForegroundColor Cyan
Write-Host ""

# Definir los módulos y sus DbContexts (rutas relativas desde la raíz del proyecto)
$modules = @(
    @{
        Project = Join-Path $projectRoot "Modules\Ecommerce.Module.User\Ecommerce.Module.User.csproj"
        DbContext = "Ecommerce.Module.User.Data.UserDbContext"
        Name = "User Module"
    },
    @{
        Project = Join-Path $projectRoot "Modules\ECommerce.Module.Product\ECommerce.Module.Products.csproj"
        DbContext = "ECommerce.Module.Products.Data.ProductsDbContext"
        Name = "Products Module"
    },
    @{
        Project = Join-Path $projectRoot "Modules\ECommerce.Module.Cart\ECommerce.Module.Cart.csproj"
        DbContext = "ECommerce.Module.Cart.Data.CartDbContext"
        Name = "Cart Module"
    }
)

# Verificar y mostrar las rutas para debug
Write-Host "Verificando rutas de proyectos..." -ForegroundColor Cyan
foreach ($module in $modules) {
    $exists = Test-Path $module.Project
    Write-Host "  $($module.Name): $($module.Project) - Existe: $exists" -ForegroundColor $(if ($exists) { "Green" } else { "Red" })
}
Write-Host ""

$successCount = 0
$errorCount = 0

foreach ($module in $modules) {
    Write-Host "----------------------------------------" -ForegroundColor Yellow
    Write-Host "Procesando: $($module.Name)" -ForegroundColor Yellow
    Write-Host "Proyecto: $($module.Project)" -ForegroundColor Gray
    Write-Host "DbContext: $($module.DbContext)" -ForegroundColor Gray
    Write-Host ""
    
    $projectPath = $module.Project
    
    # Normalizar la ruta
    if (-not [System.IO.Path]::IsPathRooted($projectPath)) {
        $projectPath = Join-Path $projectRoot $module.Project.Replace($projectRoot, "").TrimStart("\")
    }
    
    # Verificar si existe
    if (-not (Test-Path $projectPath)) {
        Write-Host "  ⚠ Advertencia: No se encontró el proyecto" -ForegroundColor Yellow
        Write-Host "    Ruta buscada: $projectPath" -ForegroundColor Yellow
        Write-Host "    Ruta raíz: $projectRoot" -ForegroundColor Yellow
        
        # Intentar buscar el archivo
        $projectName = Split-Path -Leaf $projectPath
        $found = Get-ChildItem -Path $projectRoot -Recurse -Filter $projectName -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($found) {
            Write-Host "    Archivo encontrado en: $($found.FullName)" -ForegroundColor Green
            $projectPath = $found.FullName
        } else {
            $errorCount++
            continue
        }
    }
    
    # Resolver la ruta y convertir a string explícitamente
    $projectPath = (Resolve-Path $projectPath).Path
    
    try {
        # Primero verificar que el proyecto del módulo compile
        Write-Host "  Verificando compilación del módulo..." -ForegroundColor Gray
        $buildResult = dotnet build "$projectPath" --no-incremental 2>&1 | Out-String
        
        if ($LASTEXITCODE -ne 0) {
            Write-Host "  ✗ Error de compilación en $($module.Name):" -ForegroundColor Red
            # Mostrar solo las líneas de error
            $buildResult -split "`n" | Where-Object { $_ -match "error|Error|ERROR" } | ForEach-Object { 
                Write-Host "    $_" -ForegroundColor Red 
            }
            if (-not ($buildResult -match "error")) {
                # Si no hay líneas con "error", mostrar las últimas 10 líneas
                Write-Host "    Últimas líneas del build:" -ForegroundColor Yellow
                ($buildResult -split "`n")[-10..-1] | ForEach-Object { 
                    Write-Host "    $_" -ForegroundColor Red 
                }
            }
            $errorCount++
            continue
        }
        Write-Host "  ✓ Módulo compilado correctamente" -ForegroundColor Green
        
        # Crear la migración
        Write-Host "  Creando migración..." -ForegroundColor Gray
        
        # Verificar si hay procesos bloqueando archivos
        $blockedProcesses = Get-Process | Where-Object { 
            $_.ProcessName -eq "ECommerce.Host" -or 
            $_.ProcessName -like "*dotnet*" -and $_.MainWindowTitle -like "*ECommerce*"
        } | Select-Object -First 1
        
        if ($blockedProcesses) {
            Write-Host "  ⚠ Advertencia: La aplicación podría estar ejecutándose" -ForegroundColor Yellow
            Write-Host "    Esto puede causar errores de compilación. Considera detener la aplicación primero." -ForegroundColor Yellow
            Write-Host ""
        }
        
        $migrationOutput = dotnet ef migrations add $MigrationName --project "$projectPath" --startup-project "$startupProject" --context $($module.DbContext) 2>&1
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "  ✓ Migración creada exitosamente para $($module.Name)" -ForegroundColor Green
            
            # Aplicar la migración a la base de datos
            Write-Host "  Aplicando migración a la base de datos..." -ForegroundColor Gray
            $updateOutput = dotnet ef database update --project "$projectPath" --startup-project "$startupProject" --context $($module.DbContext) 2>&1
            
            if ($LASTEXITCODE -eq 0) {
                Write-Host "  ✓ Migración aplicada correctamente a la base de datos" -ForegroundColor Green
                $successCount++
            } else {
                Write-Host "  ⚠ Migración creada pero error al aplicar a la BD:" -ForegroundColor Yellow
                $updateOutput | Select-Object -Last 10 | ForEach-Object { 
                    Write-Host "    $_" -ForegroundColor Yellow 
                }
                $successCount++ # Contamos como éxito porque la migración se creó
            }
        } else {
            Write-Host "  ✗ Error al crear migración para $($module.Name):" -ForegroundColor Red
            Write-Host ""
            
            # Verificar si es un error de migración duplicada
            $isDuplicateError = $migrationOutput | Where-Object { $_ -match "already exists|duplicate|ya existe" }
            if ($isDuplicateError) {
                Write-Host "    ⚠ Ya existe una migración con el nombre '$MigrationName'" -ForegroundColor Yellow
                Write-Host "    Usa un nombre diferente para la migración" -ForegroundColor Yellow
            } 
            # Verificar si es un error de archivos bloqueados
            elseif ($migrationOutput | Where-Object { $_ -match "being used by another process|bloqueado|locked|Access to the path" }) {
                Write-Host "    ⚠ Error: Archivos bloqueados por otro proceso" -ForegroundColor Yellow
                Write-Host "    La aplicación está ejecutándose. Por favor:" -ForegroundColor Yellow
                Write-Host "    1. Detén la aplicación (ECommerce.Host)" -ForegroundColor Yellow
                Write-Host "    2. Cierra Visual Studio si está abierto" -ForegroundColor Yellow
                Write-Host "    3. Vuelve a ejecutar el script" -ForegroundColor Yellow
            } else {
                # Mostrar todas las líneas de error importantes
                $errorLines = $migrationOutput | Where-Object { 
                    $_ -match "error|Error|ERROR|failed|Failed|FAILED|exception|Exception|Build failed|Could not|No suitable|MSB" 
                }
                
                if ($errorLines) {
                    Write-Host "    Errores encontrados:" -ForegroundColor Yellow
                    $errorLines | Select-Object -First 25 | ForEach-Object { 
                        Write-Host "    $_" -ForegroundColor Red 
                    }
                } else {
                    # Si no hay errores específicos, mostrar las últimas 20 líneas
                    Write-Host "    Últimas líneas de salida:" -ForegroundColor Yellow
                    $migrationOutput | Select-Object -Last 20 | ForEach-Object { 
                        Write-Host "    $_" -ForegroundColor Gray 
                    }
                }
            }
            $errorCount++
        }
    }
    catch {
        Write-Host "  ✗ Error: $_" -ForegroundColor Red
        $errorCount++
    }
    
    Write-Host ""
}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Resumen" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Exitosas: $successCount" -ForegroundColor Green
Write-Host "  Errores: $errorCount" -ForegroundColor $(if ($errorCount -gt 0) { "Red" } else { "Gray" })
Write-Host ""

if ($errorCount -eq 0) {
    Write-Host "✓ Todas las migraciones se crearon correctamente" -ForegroundColor Green
    exit 0
} else {
    Write-Host "✗ Algunas migraciones fallaron. Revisa los errores arriba." -ForegroundColor Red
    exit 1
}

