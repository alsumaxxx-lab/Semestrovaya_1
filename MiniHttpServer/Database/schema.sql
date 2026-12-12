PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS GameCards (
    Id          INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    Name        TEXT NOT NULL,
    "Set"       TEXT NOT NULL,
    Level       TEXT NOT NULL,
    Power       TEXT NOT NULL,
    Rarity      TEXT NOT NULL,
    Category    TEXT NOT NULL,
    Description TEXT NOT NULL,
    Image       TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS IX_GameCards_Name ON GameCards(Name);
CREATE INDEX IF NOT EXISTS IX_GameCards_Set ON GameCards("Set");
CREATE INDEX IF NOT EXISTS IX_GameCards_Category ON GameCards(Category);
