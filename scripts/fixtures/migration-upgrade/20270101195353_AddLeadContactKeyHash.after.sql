-- State: MarketplaceDbContext at AddLeadContactKeyHash. Existing Leads must survive unchanged,
-- with a NULL ContactKeyHash (legacy leads are never deduplicated against).
DO $$
DECLARE
  survivors integer;
BEGIN
  SELECT count(*) INTO survivors
  FROM "MarketplaceLeads"
  WHERE ("Id" = '0a000000-0000-0000-0000-000000000001'
         AND "UserId" IS NULL AND "Channel" = 'WhatsApp' AND "CreatedAtUtc" = '2026-12-01 10:00:00'
         AND "ContactKeyHash" IS NULL)
     OR ("Id" = '0a000000-0000-0000-0000-000000000002'
         AND "UserId" = '0c000000-0000-0000-0000-000000000001' AND "Outcome" = 'Won'
         AND "ContactedAtUtc" = '2026-12-01 12:00:00' AND "ClosedAtUtc" = '2026-12-02 09:00:00'
         AND "ContactKeyHash" IS NULL);
  IF survivors <> 2 THEN
    RAISE EXCEPTION 'Lead upgrade lost or changed existing rows: % of 2 intact', survivors;
  END IF;
END $$;
DELETE FROM "MarketplaceLeads" WHERE "Id" IN ('0a000000-0000-0000-0000-000000000001', '0a000000-0000-0000-0000-000000000002');
