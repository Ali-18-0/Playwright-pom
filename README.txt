Playwright POM project - FA23-BSCS-0084
Target: https://www.saucedemo.com

SETUP (one time)
1. Install .NET 10 SDK (or change TargetFramework in the .csproj to net8.0).
2. cd "ST Lab POM"
3. dotnet build
4. pwsh bin/Debug/net10.0/playwright.ps1 install     (downloads browsers)

RUN
   dotnet test

Screenshots are saved in bin/Debug/net10.0/
