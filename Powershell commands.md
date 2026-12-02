#migrate db

dotnet ef database update --no-build --configuration Release --project ..\EFData\EFData\EFData.csproj --startup-project WebAppCRUD\WebAppCRUD.csproj --context EFData.BokforingContext
