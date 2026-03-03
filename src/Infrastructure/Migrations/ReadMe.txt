Add-Migration InitDb -Context AppMasterDbContext -o Migrations/AppMasterDb
Add-Migration InitDb -Context AppOrganizationDbContext -o Migrations/AppOrganizationDb


Update-Database -Context AppMasterDbContext
Update-Database -Context AppOrganizationDbContext