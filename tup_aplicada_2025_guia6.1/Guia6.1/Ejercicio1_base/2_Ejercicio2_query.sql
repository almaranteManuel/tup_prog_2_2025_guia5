USE Guia6_1_Ejercicio1_manuco_db

SELECT f.Id,
		CASE WHEN f.Tipo = 1 THEN 'Rectangulo'
			WHEN f.Tipo = 2 THEN 'Circulo'
			ELSE 'No identificado'
			END AS Tipo,
		f.Area,
		f.Ancho,
		f.Largo,
		f.Radio
FROM Figuras f

USE master