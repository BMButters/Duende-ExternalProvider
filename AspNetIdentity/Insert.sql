-- === ApiScopes ===
INSERT INTO ApiScopes (Id, Name, DisplayName, Enabled) 
VALUES (1, 'weatherapi.read', 'weatherapi.read', 1);

INSERT INTO ApiScopes (Id, Name, DisplayName, Enabled) 
VALUES (2, 'weatherapi.write', 'weatherapi.write', 1);


-- === ApiResources ===
INSERT INTO ApiResources (Id, Name, DisplayName, Enabled) 
VALUES (1, 'weatherapi', 'weatherapi', 1);

-- Link ApiResource -> ApiScopes
INSERT INTO ApiResourceScopes (ApiResourceId, Scope) 
VALUES (1, 'weatherapi.read');

INSERT INTO ApiResourceScopes (ApiResourceId, Scope) 
VALUES (1, 'weatherapi.write');

-- ApiResource Secret
INSERT INTO ApiResourceSecrets (Id, ApiResourceId, Value, Type) 
VALUES (1, 1, '0dbb1854002c710d476899f99d4c0e3633fb5332497254695869ff18a38a4b0f', 'SharedSecret');


-- === Clients ===

-- Client: external-service
INSERT INTO Clients (Id, ClientId, Enabled) 
VALUES (1, 'external-service', 1);

INSERT INTO ClientSecrets (Id, ClientId, Value, Type) 
VALUES (1, 1, '8ca187c92a6a3892735ca9fdcc5af91f4f423ee8cda550158192cfe4219246ad', 'SharedSecret');

INSERT INTO ClientGrantTypes (ClientId, GrantType) 
VALUES (1, 'client_credentials');

INSERT INTO ClientScopes (Id, ClientId, Scope) 
VALUES (1, 1, 'weatherapi.read');

INSERT INTO ClientScopes (Id, ClientId, Scope) 
VALUES (2, 1, 'weatherapi.write');


-- Client: postman-test
INSERT INTO Clients (Id, ClientId, Enabled) 
VALUES (2, 'postman-test', 1);

INSERT INTO ClientSecrets (Id, ClientId, Value, Type) 
VALUES (2, 2, 'a785e86ef26ac6e0b7bd4e7507393a24cc61b3a42051a5a82199981cc9fe083a', 'SharedSecret');

INSERT INTO ClientGrantTypes (ClientId, GrantType) 
VALUES (2, 'client_credentials');

INSERT INTO ClientScopes (Id, ClientId, Scope) 
VALUES (3, 2, 'weatherapi.read');
