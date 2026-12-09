/* Pre-Deployment master script.
   Runs before schema changes are applied. Add numbered scripts alongside this one and include them with:
       :r .\0001_Example.sql
   Pre-deployment scripts must be idempotent: they run on every publish. */
PRINT '-- Starting PreDeployment Scripts';
