using System;
using PTI.ORM.DataObjects;
using PTI.ORM.BusinessObjects;

namespace PTD.Helpers
{
    public class Lookups
    {
        public static string GetStateAbbrev(int stateID)
        {
            DAOLState state = (DAOLState)DAOLState.SelectOne(stateID);
            if (state == null)
                return "Unspecified";
            return state.StateAbbrev;
        }
        public static string GetStateName(int stateID)
        {
            DAOLState state = (DAOLState)DAOLState.SelectOne(stateID);
            if (state == null)
                return "Unspecified";
            return state.StateName;
        }

        public static string GetCountryName(int countryID)
        {
            DAOLCountry country = (DAOLCountry)DAOLCountry.SelectOne(countryID);
            if (country == null)
                return "Unspecified";
            return country.CountryName;
        }


        public static string GetAttic(int attickID)
        {
            DAOLAttic attic = (DAOLAttic)DAOLAttic.SelectOne(attickID);
            if (attic == null)
                return "None";
            return attic.AtticDesc;
        }

        public static string GetBasement(int basementID)
        {
            DAOLBasement basement = (DAOLBasement)DAOLBasement.SelectOne(basementID);
            if (basement == null)
                return "None";
            return basement.Basement;
        }
        public static string GetConstruction(int constructionID)
        {
            DAOLExternalConst externalConst = (DAOLExternalConst)DAOLExternalConst.SelectOne(constructionID);
            if (externalConst == null)
                return "None";
            return externalConst.Construction;
        }
        public static string GetBuildingUse(int buildingUseID)
        {
            DAOLBldgUse bldgUse = (DAOLBldgUse)DAOLBldgUse.SelectOne(buildingUseID);
            if (bldgUse == null)
                return "None";
            return bldgUse.BldgUse;
        }
        public static string GetGarageType(int garageTypeID)
        {
            DAOLGarage garage = (DAOLGarage)DAOLGarage.SelectOne(garageTypeID);
            if (garage == null)
                return "None";
            return garage.GarageDesc;
        }
        public static string GetClass(int garageTypeID)
        {
            DAOLPropertyClass propertyClass = (DAOLPropertyClass)DAOLPropertyClass.SelectOne(garageTypeID);
            if (propertyClass == null)
                return "Unknown";

            return GetFormattedClass(propertyClass.Class, true);
        }
        public static string GetFormattedClass(object classNum, bool useDash)
        {
            if (classNum == null)
                return "0";
            string returnClass = Convert.ToString(classNum);
            while (returnClass.Length < 3)
                returnClass = "0" + returnClass;
            return (returnClass.Substring(0, 1) + "-" + returnClass.Substring(1, 2));
        }
        /*
        if (this._classId != null)
            {
                DAOLPropertyClass propertyClass = (DAOLPropertyClass)DAOLPropertyClass.SelectOne(_classId);
                _classDesc = propertyClass.ClassDesc;
            }

            if (this._townId != null)
            {
                DAOLTownship township = (DAOLTownship)DAOLTownship.SelectOne(_townId);
                _township = township.TownshipName;
            }

            if (this.ResstypeId != null)
            {
                _resType = "MISSING DATA";

                DAOLRestype restype = (DAOLRestype)DAOLRestype.SelectOne(this.ResstypeId);
                if (restype != null)
                    _resType = restype.RestypeDesc;
            }

            if (this.NeighborhoodId != null)
            {
                DAOLNeighborhood nbhd = (DAOLNeighborhood)DAOLNeighborhood.SelectOne(this.NeighborhoodId);
                if (nbhd != null)
                    _neighborhood = nbhd.NeighborhoodCode;
            }
            */
    }
}