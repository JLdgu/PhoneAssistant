#dotnet user-secrets -p Neurons.api init
#dotnet user-secrets -p Neurons.api set "Staging:Tenant" "TenantUrl"
#dotnet user-secrets -p Neurons.api set "Staging:Key" "API key"
#dotnet user-secrets -p Neurons.api set "UAT:Tenant" "TenantUrl"
#dotnet user-secrets -p Neurons.api set "UAT:Key" "API key"
dotnet user-secrets -p Neurons.api list 