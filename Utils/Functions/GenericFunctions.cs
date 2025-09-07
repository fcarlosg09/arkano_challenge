#region Usings
using System.Reflection;
using System.Runtime.Serialization;
#endregion

namespace Utils.Functions
{
	public static class GenericFunctions
	{
        #region GetDatetimeNow
        public static DateTime GetDatetimeNow()
        {
            TimeZoneInfo myZone = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");
            DateTime calculateDate = DateTime.UtcNow;
            DateTime currentDate = TimeZoneInfo.ConvertTimeFromUtc(calculateDate, myZone);
            return currentDate;
        }
        #endregion

        public static string? GetEnumMemberValue(this Enum enumValue)
        {
            var type = enumValue.GetType();
            var memberInfo = type.GetMember(enumValue.ToString());
            if (memberInfo.Length > 0)
            {
                var attr = memberInfo[0].GetCustomAttribute<EnumMemberAttribute>(false);
                if (attr != null)
                {
                    return attr.Value;
                }
            }
            return enumValue.ToString();
        }
    }
}