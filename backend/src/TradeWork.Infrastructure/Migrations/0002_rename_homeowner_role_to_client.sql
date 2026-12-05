ALTER TABLE users DROP CONSTRAINT users_role_check;

UPDATE users SET role = 'client' WHERE role = 'homeowner';

ALTER TABLE users
    ADD CONSTRAINT users_role_check CHECK (role IN ('client', 'pro'));