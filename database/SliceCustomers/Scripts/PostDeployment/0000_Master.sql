/* Post-Deployment master script.
   Runs after schema changes are applied: seed and reference data go here. Include numbered scripts with:
       :r .\0001_<Module>_SeedData.sql
   Post-deployment scripts must be idempotent (e.g. MERGE or IF NOT EXISTS): they run on every publish. */
PRINT '-- Starting PostDeployment Scripts';
