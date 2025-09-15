# export ConnectionStrings__DefaultConnection="xxx"

CONN_STR="$ConnectionStrings__DefaultConnection"
echo "Connecting to DB..."
psql "$CONN_STR"

# dotnet ef database update -c ConfigurationDbContext --connection $CONN_STR
# dotnet ef database update -c ApplicationDbContext --connection $CONN_STR
# dotnet ef database update -c PersistedGrantDbContext --connection $CONN_STR

read -p "Press Enter to exit..."