using System;

namespace SpanTools
{
    public sealed record ValueListBuilderOptions
    {
        public string? Namespace { get; set; }

        public bool IncludeAsMemory { get; set; }


        public bool IncludesJ2N
        {
            set
            {
                if (value == true)
                {
                    IncludesJ2N_2_0_Or_Greater = value;
                    IncludesJ2N_2_1_Or_Greater = value;
                    IncludesJ2N_2_2_Or_Greater = value;
                }
            }
        }

        public bool IncludesJ2N_2_0_Or_Greater { get; set; }

        public bool IncludesJ2N_2_1_Or_Greater { get; set; }

        public bool IncludesJ2N_2_2_Or_Greater { get; set; }
    }
}
