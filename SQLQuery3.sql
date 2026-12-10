-- Update the Staff test user's password hash
UPDATE dbo.[User]
SET PasswordHash = 'AQAAAAIAAYagAAAAEHcObGDiOZM/YFr1hpN4qI7zMm2pTuDa+4LhSpYEhhwwGrazvGdvkfEGwLAigNoMZw=='
WHERE UserId = 1;

-- Update the Student test user's password hash
UPDATE dbo.[User]
SET PasswordHash = 'AQAAAAIAAYagAAAAEJcgppduQq4DsRr72m3mFTIfYiHcL98a64SghvvQv/iggE15uysZGXffSzqGkLtt/Q=='
WHERE UserId = 4;