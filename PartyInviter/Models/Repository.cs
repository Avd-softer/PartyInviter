using System.Collections.Generic;
using System.Linq;

namespace PartyInviter.Models
{
    public class Repository
    {
        private static readonly List<GuestResponse> responses = new();

        public static IEnumerable<GuestResponse> Responses => responses;

        public static void AddResponse(GuestResponse response)
        {
            responses.Add(response);
        }

        // ✅ NEW METHODS
        public static int TotalCount => responses.Count;

        public static int AttendingCount =>
            responses.Count(r => r.WillAttend == true);

        public static int NotAttendingCount =>
            responses.Count(r => r.WillAttend == false);
    }
}
