/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using BH.Engine.Base;
using BH.Engine.Adapters.Rhinoceros;
using BH.oM.Geometry;
using BH.oM.Base.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BH.Engine.Grasshopper
{
    public static partial class Convert
    {
        /*******************************************/
        /**** Public Methods                    ****/
        /*******************************************/

        [Description("Converts a BHoM geometry object to its Rhino equivalent. Returns the object unchanged if it has no Rhino equivalent.")]
        [Input("x", "The object to convert to Rhino geometry.")]
        [Output("rhinoObject", "The converted Rhino geometry, the original object if no Rhino conversion is available, or null on failure.")]
        public static object ToRhino(object x)
        {
            try
            {
                if (x == null)
                    return null;
                else if (BH.Engine.Adapters.Rhinoceros.Query.IsRhinoEquivalent(x.GetType()))
                    return ((IGeometry)x).IToRhino();
                else
                    return x;
            }
            catch (Exception e)
            {
                BH.Engine.Base.Compute.RecordError("Object of type " + x.GetType().IToText() + " failed to convert to a Rhino geometry\nError: " + e.Message);
                return null;
            }
        }

        /*******************************************/
    }
}








