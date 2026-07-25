this is a .NET API project with clean architecture.
Dependency:
=> .NET 10 sdk and runtime. you can download from https://dotnet.microsoft.com/en-us/download/dotnet/10.0
Build project:
 => In project root path run this command "dotnet build -c debug"
Run project:
 => In project root path run this command "dotnet run --project TaskManagementAPI.API/TaskManagementAPI.API.csproj" or switch to TaskManagementAPI.API project path and run this command "dotnet run"

If you are using VS Code or Visual Studio,to test the api there is a .http file inside project TaskManagementAPI.API where you can simply alter the inputs and hit on "Send Request" action and this gives you response in a new tab. For this you may require REST Client extension installed.