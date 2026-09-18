# 🔐 Environment Variables Configuration Guide

## Current Setup Overview

### Development
✅ `appsettings.Development.json` - Has local database connection  
✅ Using local SQL Server: `Server=.` (trusted connection)

### Production
✅ `appsettings.json` - Can be empty or minimal  
✅ Uses environment variables for connection string

---

## How It Works

Your application is configured to read connection strings in this order:

```csharp
// Program.cs line 23
builder.Configuration.GetConnectionString("DefaultConnection")
```

This reads from:
1. **First**: Environment variables (highest priority)
2. **Then**: `appsettings.Production.json`
3. **Then**: `appsettings.json`

---

## ✅ Best Practice Setup

### Development (Local Machine)

**File**: `appsettings.Development.json`
```json
{
    "ConnectionStrings": {
        "DefaultConnection": "Server=.;Database=ClinicManagmentDb;Trusted_Connection=True;TrustServerCertificate=True"
    }
}
```
✅ Already configured correctly!

---

### Production (Environment Variables)

**Set these environment variables on your production server:**

#### Option 1: Windows Environment Variable
```
Variable Name:  ConnectionStrings__DefaultConnection
Value:          Server=YOUR_SERVER;Database=ClinicManagementSystemDB;User Id=sa;Password=YourPassword;Encrypt=True;TrustServerCertificate=True;
```

#### Option 2: Azure App Service Configuration
```
Name:   ConnectionStrings__DefaultConnection
Value:  Server=your-server.database.windows.net;Database=ClinicManagementDB;User Id=username@servername;Password=YourPassword;Encrypt=True;TrustServerCertificate=True;
```

#### Option 3: Docker Environment Variable
```dockerfile
ENV ConnectionStrings__DefaultConnection="Server=db-server;Database=ClinicManagementDB;User Id=sa;Password=YourPassword;Encrypt=True;TrustServerCertificate=True;"
```

#### Option 4: Kubernetes Secret
```yaml
apiVersion: v1
kind: Secret
metadata:
  name: clinic-secrets
type: Opaque
stringData:
  ConnectionStrings__DefaultConnection: "Server=db-server;Database=ClinicManagementDB;User Id=sa;Password=YourPassword;Encrypt=True;TrustServerCertificate=True;"
```

---

## 📝 Connection String Examples

### Local Development
```
Server=.;Database=ClinicManagmentDb;Trusted_Connection=True;TrustServerCertificate=True
```
- Uses local machine
- Windows authentication
- For development only

### SQL Server on Network
```
Server=192.168.1.100;Database=ClinicManagementDB;User Id=sa;Password=YourPassword;Encrypt=False;
```
- Specific server IP
- SQL authentication
- No encryption (not recommended for production)

### Azure SQL Database
```
Server=clinic-db.database.windows.net;Database=ClinicManagementDB;User Id=admin@clinic-db;Password=YourPassword;Encrypt=True;TrustServerCertificate=True;
```
- Azure hosted
- SQL authentication
- Encrypted connection

### AWS RDS
```
Server=clinic-db.c123456.us-east-1.rds.amazonaws.com;Database=ClinicManagementDB;User Id=admin;Password=YourPassword;Encrypt=True;TrustServerCertificate=True;
```
- AWS RDS hosted
- SQL authentication
- Encrypted connection

---

## 🖥️ How to Set Environment Variables

### Windows Server

#### Method 1: Control Panel
1. Open Control Panel → System → Advanced System Settings
2. Click "Environment Variables"
3. Click "New" under System variables
4. Variable name: `ConnectionStrings__DefaultConnection`
5. Variable value: `Server=...;Database=...;...`
6. Click OK
7. Restart application

#### Method 2: PowerShell
```powershell
# Set environment variable
[Environment]::SetEnvironmentVariable(
    "ConnectionStrings__DefaultConnection",
    "Server=YOUR_SERVER;Database=ClinicManagementDB;User Id=sa;Password=YourPassword;Encrypt=True;",
    "Machine"
)

# Verify it's set
Get-ChildItem env: | Where-Object {$_.Name -like "*Connection*"}
```

#### Method 3: Command Line
```cmd
setx ConnectionStrings__DefaultConnection "Server=YOUR_SERVER;Database=ClinicManagementDB;User Id=sa;Password=YourPassword;Encrypt=True;"
```

### IIS Application Pool

1. Open IIS Manager
2. Right-click Application Pool → Advanced Settings
3. Expand Environment
4. Click Environment Variables
5. Click "..." button
6. Add: `ConnectionStrings__DefaultConnection` = `Server=...`
7. Apply and recycle pool

### Azure App Service

1. Open Azure Portal
2. Go to your App Service
3. Settings → Configuration
4. Click "New application setting"
5. Name: `ConnectionStrings__DefaultConnection`
6. Value: `Server=...;Database=...;...`
7. Click OK and Save

### Docker

**Dockerfile**:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0
COPY --from=build /app/publish /app
WORKDIR /app
ENV ConnectionStrings__DefaultConnection="Server=db;Database=ClinicDB;User Id=sa;Password=YourPassword;"
ENTRYPOINT ["dotnet", "ClinicManagementSystem.PL.dll"]
```

**Docker Compose**:
```yaml
services:
  clinic-app:
    image: clinic-management:latest
    environment:
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=ClinicDB;User Id=sa;Password=YourPassword;
    depends_on:
      - sqlserver

  sqlserver:
    image: mcr.microsoft.com/mssql/server:latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourPassword
```

---

## ✅ Updated Configuration Guide

### appsettings.json (Production)

**Current** (with hardcoded connection):
```json
{
    "ConnectionStrings": {
        "DefaultConnection": "Server=.;Database=ClinicManagementSystemDB;Trusted_Connection=True;Encrypt=False;"
    }
}
```

**Recommended** (empty for environment variables):
```json
{
    "Logging": {
        "LogLevel": {
            "Default": "Information",
            "Microsoft.AspNetCore": "Warning"
        }
    },
    "AllowedHosts": "*"
}
```

**Alternative** (with fallback):
```json
{
    "Logging": {
        "LogLevel": {
            "Default": "Information",
            "Microsoft.AspNetCore": "Warning"
        }
    },
    "AllowedHosts": "*",
    "ConnectionStrings": {
        "DefaultConnection": ""
    }
}
```

### Why Leave It Empty?

✅ **Security**: Passwords not in source code  
✅ **Flexibility**: Different connections per environment  
✅ **Easy Deployment**: No need to modify config files  
✅ **Best Practice**: Follows Microsoft recommendations  
✅ **Secrets Management**: Use Azure KeyVault or similar  

---

## 🔍 Verify Configuration

### Check if Environment Variable is Set

**PowerShell**:
```powershell
# View all connection string variables
Get-ChildItem env: | Where-Object {$_.Name -like "*Connection*"}

# View specific variable
$env:ConnectionStrings__DefaultConnection
```

**Command Prompt**:
```cmd
echo %ConnectionStrings__DefaultConnection%
```

### Test Connection at Startup

**Add to Program.cs**:
```csharp
// After building services
var app = builder.Build();

// Test database connection
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClinicManagmentContext>();
    try
    {
        db.Database.CanConnect();
        Console.WriteLine("✅ Database connection successful!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Database connection failed: {ex.Message}");
    }
}
```

---

## 🚀 Deployment Checklist

### Before Deployment
- [ ] Verify `ConnectionStrings__DefaultConnection` is set as environment variable
- [ ] Test connection string locally
- [ ] Backup production database
- [ ] Prepare rollback plan

### During Deployment
- [ ] Set environment variable on production server
- [ ] Deploy application
- [ ] Run database migrations: `dotnet ef database update`
- [ ] Monitor application logs

### After Deployment
- [ ] Verify application starts successfully
- [ ] Test sign-up/sign-in
- [ ] Check application logs for errors
- [ ] Verify database is being used

---

## 🔒 Security Best Practices

### ✅ DO:
- Store passwords in environment variables only
- Use HTTPS for database connections
- Restrict database access by IP
- Use strong, unique passwords
- Rotate credentials regularly
- Use managed identities (Azure)
- Enable SQL Server encryption

### ❌ DON'T:
- Hardcode passwords in source code
- Commit credentials to Git
- Use simple passwords
- Store credentials in appsettings.json
- Share connection strings in Slack/Teams
- Use unencrypted connections
- Disable SSL/TLS

---

## 🆘 Troubleshooting

### Error: "Connection string is empty"

**Solution**:
1. Verify environment variable is set: `echo %ConnectionStrings__DefaultConnection%`
2. Check variable name spelling (must include `__` double underscore)
3. Restart application after setting variable
4. Check IIS Application Pool runs as correct user

### Error: "Login failed for user 'sa'"

**Solution**:
1. Verify username and password in connection string
2. Ensure user has access to database
3. Check SQL Server authentication is enabled
4. Verify firewall allows connection

### Error: "Cannot connect to server"

**Solution**:
1. Verify server name/IP is correct
2. Ensure SQL Server is running
3. Check firewall rules
4. Verify network connectivity: `ping SERVER_IP`
5. Test with SSMS first

### Application starts but can't create users

**Solution**:
1. Run migrations: `dotnet ef database update`
2. Verify database exists and tables are created
3. Check user has ALTER TABLE permissions
4. Review application logs for detailed errors

---

## 📋 Environment Variable Naming

ASP.NET Core uses `__` (double underscore) for nested configuration:

```
Config Section  →  Environment Variable
─────────────────────────────────────────
ConnectionStrings:DefaultConnection  →  ConnectionStrings__DefaultConnection
Logging:LogLevel:Default  →  Logging__LogLevel__Default
Smtp:Host  →  Smtp__Host
```

---

## ✨ Summary

Your current setup is **excellent for production**:

✅ Development uses local connection in `appsettings.Development.json`  
✅ Production can use environment variables  
✅ Follows Microsoft best practices  
✅ Secure and flexible  

### To Complete:
1. Clear the connection string from `appsettings.json` (leave empty or remove section)
2. Set `ConnectionStrings__DefaultConnection` environment variable in production
3. Deploy and test
4. Monitor logs for any connection issues

---

**Status**: ✅ Your configuration strategy is correct!
