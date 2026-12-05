ALTER TABLE users DROP COLUMN password_hash;

ALTER TABLE users ADD COLUMN external_id TEXT NOT NULL;

ALTER TABLE users ADD CONSTRAINT users_external_id_key UNIQUE (external_id);