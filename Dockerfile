FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /src

COPY NuGet.Config ./
COPY SpaceFleet.Browser.Core/SpaceFleet.Browser.Core.vbproj SpaceFleet.Browser.Core/
COPY SpaceFleet.Web/SpaceFleet.Web.csproj SpaceFleet.Web/
RUN dotnet restore SpaceFleet.Web/SpaceFleet.Web.csproj

COPY SpaceFleet/ SpaceFleet/
COPY SpaceFleet.Web/ SpaceFleet.Web/
RUN dotnet publish SpaceFleet.Web/SpaceFleet.Web.csproj -c Release --no-restore -o /output

CMD ["/bin/true"]
