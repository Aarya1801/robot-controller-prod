-- SQL schema for robot-controller-api

CREATE TABLE IF NOT EXISTS "user" (
    id SERIAL PRIMARY KEY,
    email VARCHAR(255) NOT NULL UNIQUE,
    firstname VARCHAR(100) NOT NULL,
    lastname VARCHAR(100) NOT NULL,
    passwordhash VARCHAR(255) NOT NULL,
    description VARCHAR(800),
    role VARCHAR(50),
    createddate TIMESTAMP NOT NULL,
    modifieddate TIMESTAMP NOT NULL
);

CREATE TABLE IF NOT EXISTS map (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) DEFAULT '' NOT NULL,
    description VARCHAR(800),
    rows INTEGER NOT NULL,
    columns INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS robotcommand (
    id SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL,
    description VARCHAR(800),
    ismovecommand BOOLEAN NOT NULL,
    createddate TIMESTAMP NOT NULL,
    modifieddate TIMESTAMP NOT NULL
);
