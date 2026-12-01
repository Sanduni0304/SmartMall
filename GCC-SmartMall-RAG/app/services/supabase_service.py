
import psycopg2
from app.config import settings


def get_db_connection():
    return psycopg2.connect(
        host=settings.SUPABASE_DB_HOST,
        port=settings.SUPABASE_DB_PORT,
        dbname=settings.SUPABASE_DB_NAME,
        user=settings.SUPABASE_DB_USER,
        password=settings.SUPABASE_DB_PASSWORD,
        sslmode="require",
        connect_timeout=5
    )


def test_connection():
    connection = None

    try:
        connection = get_db_connection()

        with connection.cursor() as cursor:
            cursor.execute("SELECT 1;")
            result = cursor.fetchone()

        return {
            "connected": True,
            "result": result[0]
        }

    except Exception as e:
        return {
            "connected": False,
            "error": str(e)
        }

    finally:
        if connection:
            connection.close()
            
            
def get_shops():
    connection = None

    try:
        connection = get_db_connection()

        with connection.cursor() as cursor:
            cursor.execute("""
                SELECT
                    s."Name",
                    s."Description",
                    s."UnitNumber",
                    s."OpenTime",
                    s."CloseTime",
                    f."Name" AS "FloorName",
                    c."Name" AS "CategoryName"
                FROM "Shops" s
                LEFT JOIN "Floors" f ON s."FloorId" = f."Id"
                LEFT JOIN "Categories" c ON s."CategoryId" = c."Id"
                ORDER BY s."Id";
            """)

            rows = cursor.fetchall()

            shops = []

            for row in rows:
                shops.append({
                    "name": row[0],
                    "description": row[1],
                    "unit": row[2],
                    "open_time": row[3],
                    "close_time": row[4],
                    "floor": row[5],
                    "category": row[6]
                })

            return shops

    except Exception as e:
        print(f"Shop retrieval error: {e}")
        return []

    finally:
        if connection:
            connection.close()


import re

def search_shops(search_term: str):
    connection = None

    try:
        # Remove common question words
        stop_words = {
            "where", "can", "i", "buy", "find", "get",
            "the", "a", "an", "in", "at", "is", "are",
            "do", "does", "me", "please", "gcc", "smartmall"
        }

        words = re.findall(r"[a-zA-Z]+", search_term.lower())

        keywords = [
            word for word in words
            if word not in stop_words
        ]

        if not keywords:
            return []

        connection = get_db_connection()

        query = """
            SELECT
                s."Name",
                s."Description",
                s."UnitNumber",
                s."OpenTime",
                s."CloseTime",
                f."Name" AS "FloorName",
                c."Name" AS "CategoryName"
            FROM "Shops" s
            LEFT JOIN "Floors" f ON s."FloorId" = f."Id"
            LEFT JOIN "Categories" c ON s."CategoryId" = c."Id"
            WHERE
        """

        conditions = []
        params = []

        for word in keywords:
            conditions.append("""
                (
                    s."Name" ILIKE %s
                    OR s."Description" ILIKE %s
                    OR c."Name" ILIKE %s
                    OR f."Name" ILIKE %s
                )
            """)

            pattern = f"%{word}%"
            params.extend([pattern, pattern, pattern, pattern])

        query += " OR ".join(conditions)
        query += ' ORDER BY s."Id";'

        with connection.cursor() as cursor:
            cursor.execute(query, tuple(params))
            rows = cursor.fetchall()

            return [
                {
                    "name": row[0],
                    "description": row[1],
                    "unit": row[2],
                    "open_time": row[3],
                    "close_time": row[4],
                    "floor": row[5],
                    "category": row[6]
                }
                for row in rows
            ]

    except Exception as e:
        print(f"Shop search error: {e}")
        return []

    finally:
        if connection:
            connection.close()

