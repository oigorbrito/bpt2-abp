# shellcheck disable=SC2034  # used by the scripts that source this file
# Sourced by the migration gates. One "<project relative to repo root> <DbContext>" per entry,
# host first: module tables reference no host tables, but the host owns ABP infrastructure.
BPT_MIGRATION_CONTEXTS=(
  "main/BomPraTi/BomPraTi.csproj BomPraTiDbContext"
  "modules/catalog/src/BomPraTi.Catalog/BomPraTi.Catalog.csproj CatalogDbContext"
  "modules/media/src/BomPraTi.Media/BomPraTi.Media.csproj MediaDbContext"
  "modules/sellers/src/BomPraTi.Sellers/BomPraTi.Sellers.csproj SellersDbContext"
  "modules/marketplace/src/BomPraTi.Marketplace/BomPraTi.Marketplace.csproj MarketplaceDbContext"
  "modules/ingestion/src/BomPraTi.Ingestion/BomPraTi.Ingestion.csproj IngestionDbContext"
)
