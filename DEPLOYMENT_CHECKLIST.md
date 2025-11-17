# Production Deployment Checklist

## Pre-Deployment Verification

### Code Quality
- [ ] All unit tests pass: `dotnet test`
- [ ] No build warnings: `dotnet build`
- [ ] Code review completed
- [ ] No hardcoded credentials in code
- [ ] No debug statements left
- [ ] All TODO comments addressed

### Security Review
- [ ] Remove Windows Authentication (use JWT/OAuth)
- [ ] Connection string moved to Azure Key Vault (not in appsettings)
- [ ] API endpoints have proper authorization
- [ ] SQL injection protection (EF Core parameterized queries - ? already done)
- [ ] Input validation on all endpoints
- [ ] CORS policy configured if needed
- [ ] API rate limiting implemented
- [ ] HTTPS enforced

### Database
- [ ] SQL Server backup configured
- [ ] Database indexes created for performance
- [ ] Database integrity checks run
- [ ] Test migration path documented
- [ ] Rollback plan documented

### Performance
- [ ] Load testing completed
- [ ] Database query performance optimized
- [ ] Caching strategy implemented (if needed)
- [ ] Connection pooling configured
- [ ] No N+1 queries

### Monitoring & Logging
- [ ] Structured logging configured (Serilog)
- [ ] Application Insights/monitoring setup
- [ ] Error alerting configured
- [ ] Performance monitoring enabled
- [ ] Audit logging for financial transactions

### Documentation
- [ ] API documentation updated
- [ ] Deployment guide written
- [ ] Rollback procedure documented
- [ ] Emergency contact list updated
- [ ] Runbooks created for common tasks

---

## Deployment Steps

### 1. Prepare Production Database

```sql
-- On production SQL Server

-- Create database (if not exists)
CREATE DATABASE Adhesive;

-- Create login (if needed)
CREATE LOGIN [domain\username] FROM WINDOWS;

-- Create user in database
USE Adhesive;
CREATE USER [domain\username] FOR LOGIN [domain\username];

-- Grant permissions
ALTER ROLE db_datareader ADD MEMBER [domain\username];
ALTER ROLE db_datawriter ADD MEMBER [domain\username];
ALTER ROLE db_ddladmin ADD MEMBER [domain\username];
```

### 2. Apply Database Migration

```bash
# From CI/CD pipeline or deployment machine
cd D:\Adhesive

# Point to production database
set ASPNETCORE_ENVIRONMENT=Production

# Apply migration
dotnet ef database update --project . --connection "Server=<prod-server>;Database=Adhesive;Trusted_Connection=True;"
```

### 3. Deploy Application

```bash
# Build release version
dotnet build -c Release

# Publish
dotnet publish -c Release -o ./publish

# Deploy to IIS or App Service
# Copy ./publish folder to target location
```

### 4. Configure App Settings

Create `appsettings.Production.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.EntityFrameworkCore": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "AdhesiveDb": "Server=<prod-server>;Database=Adhesive;Trusted_Connection=True;"
  },
  "Kestrel": {
    "Endpoints": {
      "Https": {
        "Url": "https://<domain>:443"
      }
    }
  }
}
```

**?? IMPORTANT:** Use Azure Key Vault or environment variables for connection strings, not appsettings.

### 5. Configure IIS (if hosting on IIS)

```powershell
# Create application pool
New-WebAppPool -Name "AdhesiveAPI" -Force
$appPool = Get-WebAppPool -Name "AdhesiveAPI"
$appPool.ProcessModel.IdentityType = "ApplicationPoolIdentity"
$appPool | Set-WebAppPool

# Create website
New-WebSite -Name "AdhesiveAPI" `
    -Port 443 `
    -Protocol https `
    -PhysicalPath "C:\inetpub\AdhesiveAPI" `
    -ApplicationPool "AdhesiveAPI" `
    -SslCertificateThumbprint "<cert-thumbprint>"

# Add application pool identity to SQL Server login
# (Run on SQL Server)
# CREATE LOGIN [IIS AppPool\AdhesiveAPI] FROM WINDOWS;
```

### 6. Configure SSL/TLS

```powershell
# Create self-signed cert for testing
$cert = New-SelfSignedCertificate -CertStoreLocation cert:\LocalMachine\My `
    -DnsName "api.adhesiveerp.com" `
    -FriendlyName "AdhesiveAPI"

# For production: install real certificate from CA
# Bind to IIS site
# netsh http add sslcert ipport=0.0.0.0:443 certhash=<thumbprint> appid={GUID}
```

### 7. Verify Deployment

```bash
# Health check endpoint
curl https://<domain>/swagger
curl https://<domain>/api/accounts/company/1

# Check logs
tail -f /path/to/logs/adhesive*.log

# Database connectivity test
sqlcmd -S <prod-server> -E -Q "SELECT COUNT(*) FROM Adhesive.dbo.Companies"
```

---

## Rollback Plan

### If deployment fails:

```bash
# Option 1: Restore previous application version
# Copy previous ./publish folder back to deployment location
# Restart application

# Option 2: Rollback database migration
dotnet ef database update <PreviousMigrationName> --project .

# Option 3: Full rollback
# 1. Stop application
# 2. Restore database from backup
# 3. Deploy previous application version
# 4. Verify application health
```

---

## Post-Deployment Checklist

- [ ] API health check passed
- [ ] Database connectivity verified
- [ ] Logs monitored for errors
- [ ] Performance metrics normal
- [ ] Create sample journal entry
- [ ] Verify journal persisted in database
- [ ] Test account creation
- [ ] Run smoke tests
- [ ] Verify backups are running
- [ ] Document any issues encountered

---

## Performance Optimization Tips

### Database
```csharp
// Add indexes for frequently queried columns
modelBuilder.Entity<Journal>()
    .HasIndex(j => j.CompanyId)
    .IsUnique(false);

modelBuilder.Entity<JournalLine>()
    .HasIndex(jl => jl.JournalId)
    .IsUnique(false);
```

### Queries
```csharp
// Use Select to project only needed columns
var journals = await _context.Journals
    .Where(j => j.CompanyId == companyId)
    .Select(j => new { j.Id, j.JournalNo, j.JournalDate })
    .ToListAsync();

// Use AsNoTracking for read-only queries
var accounts = await _context.Accounts
    .AsNoTracking()
    .ToListAsync();
```

### Caching
```csharp
// Cache frequently accessed master data
services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
});
```

---

## Monitoring Setup

### Application Insights (Azure)

```csharp
// Add to Program.cs
builder.Services.AddApplicationInsightsTelemetry();

// In appsettings.Production.json
{
  "ApplicationInsights": {
    "InstrumentationKey": "<key>"
  }
}
```

### Structured Logging (Serilog)

```csharp
// Add to Program.cs
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File("logs/adhesive-.log", 
        rollingInterval: RollingInterval.Day)
    .WriteTo.ApplicationInsights(telemetryClient, TelemetryConverter.Traces)
    .CreateLogger();

builder.Host.UseSerilog();
```

---

## Disaster Recovery

### Database Backup Schedule

```sql
-- Full backup daily
BACKUP DATABASE [Adhesive] 
TO DISK = 'D:\Backups\Adhesive_Full_*.bak'
WITH INIT, CHECKSUM;

-- Transaction log backup every 15 minutes
BACKUP LOG [Adhesive]
TO DISK = 'D:\Backups\Adhesive_Log_*.trn'
WITH INIT, CHECKSUM;
```

### Recovery Procedure

```sql
-- Restore from full backup
RESTORE DATABASE [Adhesive]
FROM DISK = 'D:\Backups\Adhesive_Full_20250115.bak'
WITH NORECOVERY;

-- Restore to specific point in time
RESTORE LOG [Adhesive]
FROM DISK = 'D:\Backups\Adhesive_Log_20250115.trn'
WITH STOPAT = '2025-01-15 14:30:00', RECOVERY;
```

---

## Communication Plan

### Status Page
- Update status page when deploying
- Keep customers informed of maintenance window

### Notification
- Email stakeholders before deployment
- Provide rollback timeline
- Document any known issues

### Post-Incident Review
- Document what happened
- Document what could be improved
- Update runbooks based on lessons learned

---

## Sign-Off

- [ ] Development Lead Sign-Off: ___________ Date: ___
- [ ] DBA Sign-Off: ___________ Date: ___
- [ ] Security Review Sign-Off: ___________ Date: ___
- [ ] Operations Lead Sign-Off: ___________ Date: ___

---

**Deployment Ready: [  ] Yes  [  ] No**

If NO, return to issues and resolve before proceeding.

---

*Generated as part of AdhesiveERP scaffolding project*
*Keep this checklist with production deployment artifacts*
