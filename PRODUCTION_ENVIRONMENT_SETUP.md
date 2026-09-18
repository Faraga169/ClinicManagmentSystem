# 🔧 Setup & Configuration Guide - Environment Variables

## ✅ Your Configuration is Now Optimized!

### What Changed
```
BEFORE:
✅ appsettings.json had hardcoded connection string

AFTER:
✅ appsettings.json is empty (production best practice)
✅ appsettings.Development.json has local connection
✅ Production uses environment variables
```

---

## 📁 Your Setup

### Development (Local Machine)

**File**: `appsettings.Development.json`
```json
{
    "Logging": {
        "LogLevel": {
            "Default": "Information",
            "Microsoft.AspNetCore": "Warning"
        }
    },
    "ConnectionStrings": {
        "DefaultConnection": "Server=.;Database=ClinicManagmentDb;Trusted_Connection=True;TrustServerCertificate=True"
    }
}
```

✅ **Status**: Ready to use locally  
✅ **Run**: `dotnet run` will use this file  
✅ **Database**: `ClinicManagmentDb`  

---

### Production (Environment Variables)

**File**: `appsettings.json`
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

✅ **Status**: Clean and secure  
✅ **No secrets**: No connection string in source code  
✅ **Environment-based**: Uses system environment variables  

---

## 🚀 Development Mode (Your Local Machine)

### Everything Already Works!

Just run:
```bash
cd D:\ITI\ClinicManagementSystem.PL
dotnet run
```

✅ Automatically uses `appsettings.Development.json`  
✅ Connects to local SQL Server  
✅ `ClinicManagmentDb` database  
✅ Sign-up and Sign-in working  

---

## 🌍 Production Mode (Server Deployment)

### Step 1: Set Environment Variable

**On Windows Server:**

#### PowerShell (Recommended)
```powershell
# Set the environment variable
[Environment]::SetEnvironmentVariable(
    "ConnectionStrings__DefaultConnection",
    "Server=YOUR_PRODUCTION_SERVER;Database=ClinicManagementDB;User Id=sa;Password=YourStrongPassword;Encrypt=True;TrustServerCertificate=True;",
    "Machine"
)

# Verify it's set
Get-ChildItem env: | Where-Object {$_.Name -eq "ConnectionStrings__DefaultConnection"}

# Restart application pool or service
```

**Replace these values:**
- `YOUR_PRODUCTION_SERVER` - Your database server address
- `YourStrongPassword` - Your secure password

#### Environment Variable Path
```
Name: ConnectionStrings__DefaultConnection
Value: Server=YOUR_SERVER;Database=ClinicManagementDB;User Id=sa;Password=YourPassword;Encrypt=True;TrustServerCertificate=True;
```

---

### Step 2: Deploy Application

```bash
# Build release version
dotnet publish -c Release -o ./publish

# Upload to server
# Copy contents of ./publish to server
```

---

### Step 3: Run Application

**On Windows Server:**
```cmd
# If running as console
cd C:\app\clinic
dotnet ClinicManagementSystem.PL.dll

# If running as Windows Service
net start ClinicManagementService
```

**With IIS:**
```
1. Create application pool
2. Create website pointing to publish folder
3. Set environment variable in Application Pool settings
4. Start application pool
```

---

## 📋 Connection String Template

Copy and customize for your environment:

### Local Development (Already Working)
```
Server=.;Database=ClinicManagmentDb;Trusted_Connection=True;TrustServerCertificate=True
```

### Production SQL Server
```
Server=db-server-name;Database=ClinicManagementDB;User Id=admin;Password=YourStrongPassword123!;Encrypt=True;TrustServerCertificate=True;
```

### Production Azure SQL
```
Server=clinic-db.database.windows.net;Database=ClinicManagementDB;User Id=admin@clinic-db;Password=YourStrongPassword123!;Encrypt=True;Connection Timeout=30;
```

### Production AWS RDS
```
Server=clinic-db.c123456.us-east-1.rds.amazonaws.com;Database=ClinicManagementDB;User Id=admin;Password=YourStrongPassword123!;Encrypt=True;
```

---

## ✅ Verification Checklist

### Development Environment
- [ ] `appsettings.Development.json` has local connection string
- [ ] `dotnet run` works
- [ ] Can sign up and sign in locally
- [ ] Database creates tables automatically

### Production Environment
- [ ] Connection string stored in environment variable only
- [ ] No passwords in source code
- [ ] `appsettings.json` has no connection string
- [ ] Set `ConnectionStrings__DefaultConnection` on server
- [ ] Application starts successfully
- [ ] Can create/login users
- [ ] Database migrations applied

---

## 🔒 Security Checklist

### ✅ DO:
- [x] Development: Connection string in `appsettings.Development.json`
- [x] Production: Connection string in environment variable
- [x] Use HTTPS for database connections (`Encrypt=True`)
- [x] Use strong passwords (min 12 characters)
- [x] Include special characters in password
- [x] Rotate credentials regularly
- [x] Restrict database access by IP address

### ❌ DON'T:
- [ ] Never commit passwords to Git
- [ ] Never put production secrets in `appsettings.json`
- [ ] Never use `Encrypt=False` in production
- [ ] Never use generic passwords like "password"
- [ ] Never share connection strings
- [ ] Never disable `TrustServerCertificate` in production

---

## 🆘 Troubleshooting

### Problem: "Connection string is empty in production"

**Cause**: Environment variable not set

**Solution**:
```powershell
# Verify environment variable is set
Get-ChildItem env: | Where-Object {$_.Name -like "*Connection*"}

# If not set, run:
[Environment]::SetEnvironmentVariable(
    "ConnectionStrings__DefaultConnection",
    "Server=YOUR_SERVER;Database=ClinicManagementDB;User Id=sa;Password=YourPassword;Encrypt=True;",
    "Machine"
)

# Restart application
```

### Problem: "Cannot connect to database in production"

**Cause**: Firewall or network issue

**Solution**:
```powershell
# Test SQL Server connectivity
Test-NetConnection -ComputerName YOUR_SERVER -Port 1433

# If connection fails, check:
# 1. SQL Server is running
# 2. Firewall allows port 1433
# 3. Server name/IP is correct
# 4. Credentials are correct
```

### Problem: "Login failed for user"

**Cause**: Wrong username or password

**Solution**:
1. Verify credentials in environment variable
2. Check SQL Server has that user created
3. Verify user has access to the database
4. Reset password if forgotten

### Problem: "Application works locally but fails in production"

**Cause**: Usually connection string issue

**Solution**:
```powershell
# 1. Verify connection string is correct
$env:ConnectionStrings__DefaultConnection

# 2. Test with SSMS first
# Use same connection string in SQL Server Management Studio

# 3. Check application logs
# Look for detailed error messages

# 4. Verify database exists
# In SQL Server, run: SELECT name FROM sys.databases;
```

---

## 📝 Configuration Summary

| Environment | Config File | Database | Status |
|-------------|-------------|----------|--------|
| **Development** | appsettings.Development.json | ClinicManagmentDb (Local) | ✅ Ready |
| **Production** | appsettings.json (empty) | Uses env variable | ✅ Secure |

---

## 🎯 Next Actions

### For Development
1. ✅ Run `dotnet run`
2. ✅ Test sign-up/sign-in
3. ✅ Done! Everything works

### For Production
1. Prepare SQL Server instance
2. Create database user with strong password
3. Set `ConnectionStrings__DefaultConnection` environment variable
4. Deploy application
5. Run database migrations
6. Test authentication

---

## 🔑 Key Concepts

### Why Environment Variables?
- ✅ Keep secrets out of source code
- ✅ Easy to change per environment
- ✅ No need to modify config files during deployment
- ✅ Follow Microsoft and industry best practices
- ✅ Secure by default

### How ASP.NET Core Reads Configuration
1. **Highest Priority**: Environment Variables
2. **Then**: appsettings.{Environment}.json (appsettings.Production.json)
3. **Then**: appsettings.json (base settings)

So in production:
```
Environment Variable (ConnectionStrings__DefaultConnection)
         ↓
       Wins
         ↓
    appsettings.json (ignored/empty)
```

---

## ✨ You're All Set!

Your application is now configured correctly for both environments:

✅ **Development**: Uses local SQL Server automatically  
✅ **Production**: Reads connection from environment variable  
✅ **Security**: No passwords in source code  
✅ **Flexibility**: Easy to switch between environments  
✅ **Best Practice**: Follows Microsoft recommendations  

### Get Started
```bash
cd D:\ITI\ClinicManagementSystem.PL
dotnet run
```

Then visit: `http://localhost:5000/Guest/Guest/SignUp`

**Enjoy your working clinic management system!** 🎉

---

**Last Updated**: 2024
**Status**: ✅ Optimized & Secure
