USE exam_results_db;
DROP TABLE IF EXISTS users;

CREATE TABLE users (
      user_id INT AUTO_INCREMENT PRIMARY KEY,
      username VARCHAR(50) NOT NULL UNIQUE,
      full_name VARCHAR(100) NOT NULL,
      password_hash VARCHAR(255) NOT NULL,
      role ENUM('Admin', 'lecturer', 'Student') NOT NULL DEFAULT 'Student',
      created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
      );
      
      INSERT INTO users (username, full_name, password_hash, role)
      VALUES
      ('ADM001', 'Dr. Grace Mwangi', SHA2('Admin@123', 256), 'Admin'),
      ('BIT/001/2026', 'Brian Kamau', SHA2('Student@123', 256), 'Student');
      