# CarPool

## Adding Migration

To add a migration, use the following command:

dotnet ef migrations add InitialCreate --context CarPoolDbContext --project Infrastructure/Carpool.Infrastructure.csproj --startup-project Carpool.Api/Carpool.Api.csproj

## Creating Docker image:
Go to \CarPool\CarPoolBackend

docker build -t ecs/carpool -f ./CarPool.Api/Dockerfile .

## How to Do Pull Requests

Follow these steps to create a pull request:

1. **Switch to the master branch:**
    git checkout master
    
2. **Pull the latest changes:**
    git pull
    
3. **Switch to your feature branch:**
    git checkout feature-branch
    
4. **Rebase your feature branch with master:**
    git rebase master
    
5. **Push your changes:**

    - If pushing for the first time:
        git push --set-upstream origin feature-branch
        
    - If pushing updates:
        git push --force
