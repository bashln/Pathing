using System.Runtime.CompilerServices;
using BhModule.Community.Pathing.Utility;
using TmfLib;
using TmfLib.Attributes;

namespace BhModule.Community.Pathing.Entity {
    public partial class StandardTrail {

        private const string ATTR_MAPSHOWDIRECTION = "mapshowdirection";

        public bool MapShowDirection { get; set; }

        /// <summary>
        /// mapshowdirection
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Populate_MapShowDirection(AttributeReader collection, IPackResourceManager resourceManager) {
            this.MapShowDirection = _packState.UserResourceStates.Population.TrailPopulationDefaults.MapShowDirection;

            { if (collection.TryPopAttribute(ATTR_MAPSHOWDIRECTION, out var attribute)) this.MapShowDirection = attribute.GetValueAsBool(); }
        }

    }
}
