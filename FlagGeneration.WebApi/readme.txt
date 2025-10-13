test locally:
1. Run FlagGeneration.WebApi project
2. Visit https://localhost:7073/flag?seed=123
3. svg should be returned/downloaded in browser

deploy:
1. cd C:\Workspace\VisualStudio\ImageGeneration
2. dotnet publish FlagGeneration.WebApi -c Release -o out
3. cd C:\Workspace\VisualStudio\ImageGeneration\FlagGeneration.WebApi\bin\Release\net6.0
4. scp -r * <user><ip>:/opt/flagsvc/
5. connect to VPS
6. on VPS: sudo systemctl restart flagsvc

how to test a seed on the server:
info: deployed endpoint (that takes client requests) is "etc/nginx/sites-available/flagsvc (show content with "cat etc/nginx/sites-available/flagsvc")
1. connect to vps (ssh <user>@<ip>)
2. on VPS: curl -i "https://flags.psvacha.net/flag?seed=123"
3. on VPS: journalctl -u flagsvc -e