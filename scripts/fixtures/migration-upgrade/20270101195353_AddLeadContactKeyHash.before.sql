-- State: MarketplaceDbContext at InitialMarketplace (no ContactKeyHash column yet).
-- Leads created before the upgrade, one anonymous and one authenticated, with follow-up data.
DELETE FROM "MarketplaceLeads" WHERE "Id" IN ('0a000000-0000-0000-0000-000000000001', '0a000000-0000-0000-0000-000000000002');
INSERT INTO "MarketplaceLeads"
  ("Id", "ListingId", "UserId", "Channel", "CreatedAtUtc", "ContactedAtUtc", "ClosedAtUtc", "Outcome", "ExtraProperties", "ConcurrencyStamp")
VALUES
  ('0a000000-0000-0000-0000-000000000001', '0b000000-0000-0000-0000-000000000001', NULL,
   'WhatsApp', '2026-12-01 10:00:00', NULL, NULL, NULL, '{}', 'upgrade-fixture-1'),
  ('0a000000-0000-0000-0000-000000000002', '0b000000-0000-0000-0000-000000000001', '0c000000-0000-0000-0000-000000000001',
   'WhatsApp', '2026-12-01 11:00:00', '2026-12-01 12:00:00', '2026-12-02 09:00:00', 'Won', '{}', 'upgrade-fixture-2');
