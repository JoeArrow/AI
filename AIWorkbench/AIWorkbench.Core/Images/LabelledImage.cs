#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

namespace AIWorkbench.Core.Images
{
    // ----------------------------------------------------
    /// <summary>
    ///     A picture together with the category a person says it belongs to.
    /// </summary>

    public class LabelledImage
    {
        // ------------------------------------------------
        /// <summary>
        ///     Pairs a picture with its category.
        /// </summary>
        /// <param name="image">
        ///     The picture.
        /// </param>
        /// <param name="category">
        ///     The category name. Must not be blank.
        /// </param>

        public LabelledImage(RawImage image, string category)
        {
            ArgumentNullException.ThrowIfNull(image);
            ArgumentException.ThrowIfNullOrWhiteSpace(category);

            Image = image;
            Category = category;
        }

        // ------------------------------------------------
        /// <summary>
        ///     The picture.
        /// </summary>

        public RawImage Image { get; }

        // ------------------------------------------------
        /// <summary>
        ///     The category the picture belongs to.
        /// </summary>

        public string Category { get; }
    }
}
