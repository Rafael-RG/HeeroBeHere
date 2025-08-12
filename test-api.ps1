try {
    Write-Host "Probando API test primero..."
    $testResponse = Invoke-RestMethod -Uri "http://localhost:7071/api/test" -Method GET -ErrorAction Stop
    Write-Host "Test API funcionando: $testResponse"
    
    Write-Host "Ahora probando API GetAllServices..."
    $response = Invoke-RestMethod -Uri "http://localhost:7071/api/GetAllServices" -Method GET -ErrorAction Stop
    Write-Host "Respuesta exitosa!"
    Write-Host "Cantidad de servicios: $($response.Count)"
    $response | ConvertTo-Json -Depth 5
} catch {
    Write-Host "Error al probar la API:"
    Write-Host $_.Exception.Message
    Write-Host "Detalles del error:"
    Write-Host $_.Exception
}
