# CarPool

Adding migration:
dotnet ef migrations add InitialCreate --context CarPoolDbContext --project Infrastructure/Carpool.Infrastructure.csproj --startup-project Carpool.Api/Carpool.Api.csproj

How to do pull requests:
git checkout master
gitp pull
git checkout feature-branch
git rebase master

git push --set-upstream origin feature-branch  // if pushing first time   
git push --force // if pushing not the first time
