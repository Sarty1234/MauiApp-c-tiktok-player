

CREATE TABLE IF NOT EXISTS record (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  url VARCHAR(25) NOT NULL UNIQUE,
  date_added TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);



-- ----------------------------------------------
--    Insert values, no error on duplicate
-- ----------------------------------------------

-- INSERT OR IGNORE INTO record (url)
-- VALUES
--     ('1'),
--     ('2');


-- ----------------------------------------------
--                 Pop one value
-- ----------------------------------------------

-- DELETE FROM record
-- WHERE id = (
--     SELECT id FROM record
--     ORDER BY id ASC
--     LIMIT 1
-- )
-- RETURNING url;


-- ----------------------------------------------
--             Pop multiple values
-- ----------------------------------------------

-- DELETE FROM record
-- WHERE id IN (
--     SELECT id FROM record
--     ORDER BY id ASC
--     LIMIT 10
-- )
-- RETURNING url;


