using System;

namespace MyHealth.Model
{
    // One row means the sample data was seeded; deleting users or tenants never clears it.
    public class SeedMarker
    {
        public int SeedMarkerId { get; set; }

        public DateTime CompletedAt { get; set; }
    }
}
