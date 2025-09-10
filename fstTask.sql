select * from records;

SELECT SUM(even_int) AS total_sum FROM records;


SELECT PERCENTILE_CONT(0.5) WITHIN GROUP (ORDER BY dbl) AS median FROM records;
