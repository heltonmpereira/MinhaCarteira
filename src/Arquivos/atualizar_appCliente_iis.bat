cd c:\inetpub\wwwroot\MinhaCarteira

del appsettings.Production.json
copy _appsettings.Production.json appsettings.Production.json
rem ren app_offline.htm _app_offline.htm