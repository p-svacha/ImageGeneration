1. Run FlagGeneration.WebApi project
2. Visit https://localhost:7073/flag?seed=123&format=svg&w=1200&h=800
3. svg should be returned/downloaded in browser

deploy:
1.  cd C:\Workspace\VisualStudio\ImageGeneration
2. dotnet publish FlagGeneration.WebApi -c Release -o out
3. cd C:\Workspace\VisualStudio\ImageGeneration\FlagGeneration.WebApi\bin\Release\net6.0
4. scp -r * root@217.154.9.148:/opt/flagsvc/
5. connect to VPS
6. sudo systemctl restart flagsvc

how to test a seed on the server:
1. connect to vps (ssh root@217.154.9.148)
2. curl -i "https://flags.psvacha.net/flag?seed=-1406234058"
3. journalctl -u flagsvc -e