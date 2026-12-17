CREATE TABLE proyek(
	id_proyek SERIAL PRIMARY KEY,
	nama_proyek VARCHAR(80) UNIQUE NOT NULL,
	client VARCHAR(80) NOT NULL,
	budget INT NOT NULL
);

CREATE TABLE developer(
	id_dev SERIAL PRIMARY KEY,
	id_proyek INT REFERENCES proyek(id_proyek) ON DELETE CASCADE,
	nama_dev VARCHAR(80) UNIQUE NOT NULL,
	status_kontrak VARCHAR(40) NOT NULL,
	fitur_selesai INT NOT NULL,
	jumlah_bug INT NOT NULL
);

INSERT INTO proyek(nama_proyek, client, budget) VALUES
	('Web Company Profile', 'CV Sejahtera', 8000000),
	('Sistem Parkir QR', 'Dinas Perhubungan', 15000000),
	('IoT Agriculture App', 'Tani Maju Indonesia', 25000000),
	('E-Commerce Startup', 'PT Maju Mundur', 100000000),
	('AI Fraud Detection', 'Unicorn Fintech', 150000000);

INSERT INTO developer(id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug) VALUES
	(24, 'Amelia Maharani', 'Fulltime', 50, 5),
	(25, 'Juan Sipayung', 'Fulltime', 40, 10),
	(26, 'Theo Sanyoto', 'Freelance', 60, 5),
	(27, 'Guntur Dharma', 'Freelance', 45, 15), 
	(28, 'Muhammad Adhiim', 'Fulltime', 30, 20);
	
CREATE FUNCTION fn_insert_developer(
	p_id_proyek INT,
	p_nama_dev VARCHAR,
	p_status_kontrak VARCHAR,
	p_fitur_selesai INT, 
	p_jumlah_bug INT
) RETURNS INT AS $$
BEGIN
	INSERT INTO developer(id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug) VALUES
	(p_id_proyek, p_nama_dev, p_status_kontrak, p_fitur_selesai, p_jumlah_bug);
	RETURN 1;
END;
$$ LANGUAGE plpgsql;

CREATE FUNCTION fn_update_developer(
	p_id_dev INT, p_id_proyek INT, p_nama_dev VARCHAR, p_status_kontrak VARCHAR, 
	p_fitur_selesai INT, p_jumlah_bug INT
) RETURNS INT AS $$
BEGIN
	UPDATE developer
	SET id_proyek = p_id_proyek, nama_dev = p_nama_dev, status_kontrak = p_status_kontrak, 
	fitur_selesai = p_fitur_selesai, jumlah_bug = p_jumlah_bug
	WHERE id_dev = p_id_dev;
	
	IF FOUND THEN RETURN 1;
	ELSE RETURN 0;
	END IF;
END;
$$ LANGUAGE plpgsql;

CREATE FUNCTION fn_delete_developer(
	p_id_dev INT
) RETURNS INT AS $$
BEGIN
	DELETE FROM developer WHERE id_dev = p_id_dev;
	IF FOUND THEN RETURN 1;
	ELSE RETURN 0;
	END IF;
END;
$$ LANGUAGE plpgsql;