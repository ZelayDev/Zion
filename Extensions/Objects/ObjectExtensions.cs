namespace Zion
{
    public static class ObjectExtensions
    {
        extension(object Object)
        {
            public string ToNotNullString()
            {
                return Object.ToNotNullString("null");
            }

            public string ToNotNullString(string Nullable)
            {
                return Object?.ToString() ?? Nullable;
            }


            public static void Swap<T>(ref T A, ref T B)
            {
                (A, B) = (B, A);
            }


            public static bool CompareReferences<T>(T? A, T? B, out bool Result) where T : class
            {
                if (ReferenceEquals(A, B))
                {
                    Result = true;
                    return true;
                }

                if (A is null || B is null)
                {
                    Result = false;
                    return true;
                }

                Result = false;
                return false;
            }
        }
    }
}