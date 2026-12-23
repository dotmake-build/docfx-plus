@echo off
setlocal enabledelayedexpansion

set projectName=DotMake.DocfxPlus.Cli
set srcFolder=..\src
set publishFolder=..\publish
set publishedCount=0

dotnet clean %srcFolder%\%projectName%\%projectName%.csproj --configuration Release
if %ERRORLEVEL% neq 0 goto :Exit

::This ensures the generated plugin files exist before publish evaluates the wildcard for the template folder
dotnet build %srcFolder%\%projectName%\%projectName%.csproj --configuration Release
if %ERRORLEVEL% neq 0 goto :Exit

for %%f in (
  net10.0
  net11.0
) do (
  setlocal EnableDelayedExpansion
  set outputFolder=%publishFolder%\%projectName%-%%f
  
  if exist "!outputFolder!" rmdir /S /Q "!outputFolder!"

  dotnet publish %srcFolder%\%projectName%\%projectName%.csproj --configuration Release --framework %%f --output !outputFolder!
  if %ERRORLEVEL% neq 0 goto :Exit
  set /a publishedCount+=1
  set published[!publishedCount!]=Published "%projectName%" to "!outputFolder!" folder.
)


:Exit
echo:
echo ----------------------------------------------------

for /l %%i in (1, 1, %publishedCount%) do (
  echo %%i. !published[%%i]!
)
echo:

if %ERRORLEVEL% neq 0 (
  echo Script stopped with error!
) else (
  echo Script completed successfully.
)

echo ----------------------------------------------------
echo:

pause