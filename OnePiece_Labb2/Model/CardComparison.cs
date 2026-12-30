using System;
using System.Collections.Generic;
using System.Text;

namespace OnePiece_Labb2.Model
{
    internal class CardComparison
    {
        public CardVersion CardVersion { get; set; } = null!;
        public int OwnedQuantity { get; set; }
        public int RequiredQuantity { get; set; }

        public int MissingQuantity =>
            Math.Max(0, RequiredQuantity - OwnedQuantity);
    }
}
