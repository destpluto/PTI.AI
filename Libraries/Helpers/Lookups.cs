using System;
using System.Linq;
using NHibernate;
using PTD.ORM;

namespace PTD.Helpers
{
    public class Lookups
    {
        public static string GetStateAbbrev(int stateID)
        {
            using ISession session = NHibernateHelper.OpenSession();
            State state = session.Query<State>().FirstOrDefault(s => s.StateID == stateID);
            if (state == null)
                return "Unspecified";
            return state.StateAbbrev;
        }
        public static string GetStateName(int stateID)
        {
            using ISession session = NHibernateHelper.OpenSession();
            State state = session.Query<State>().FirstOrDefault(s => s.StateID == stateID);
            if (state == null)
                return "Unspecified";
            return state.StateName;
        }

        public static string GetCountryName(int countryID)
        {
            using ISession session = NHibernateHelper.OpenSession();
            LCountry country = session.Query<LCountry>().FirstOrDefault(c => c.CountryId == countryID);
            if (country == null)
                return "Unspecified";
            return country.CountryFullName;
        }

        public static string GetAttic(int attickID)
        {
            using ISession session = NHibernateHelper.OpenSession();
            LAttic attic = session.Query<LAttic>().FirstOrDefault(a => a.AtticId == attickID);
            if (attic == null)
                return "None";
            return attic.AtticDesc;
        }

        public static string GetBasement(int basementID)
        {
            using ISession session = NHibernateHelper.OpenSession();
            LBasement basement = session.Query<LBasement>().FirstOrDefault(b => b.BasementId == basementID);
            if (basement == null)
                return "None";
            return basement.Basement;
        }
        public static string GetConstruction(int constructionID)
        {
            using ISession session = NHibernateHelper.OpenSession();
            LExternalConst externalConst = session.Query<LExternalConst>().FirstOrDefault(e => e.ConstructionId == constructionID);
            if (externalConst == null)
                return "None";
            return externalConst.Construction;
        }
        public static string GetBuildingUse(int buildingUseID)
        {
            using ISession session = NHibernateHelper.OpenSession();
            LBldgUse bldgUse = session.Query<LBldgUse>().FirstOrDefault(b => b.BldgUseId == buildingUseID);
            if (bldgUse == null)
                return "None";
            return bldgUse.BldgUse;
        }
        public static string GetGarageType(int garageTypeID)
        {
            using ISession session = NHibernateHelper.OpenSession();
            LGarage garage = session.Query<LGarage>().FirstOrDefault(g => g.GarageId == garageTypeID);
            if (garage == null)
                return "None";
            return garage.GarageDesc;
        }
        public static string GetClass(int classId)
        {
            using ISession session = NHibernateHelper.OpenSession();
            PropertyClass propertyClass = session.Query<PropertyClass>().FirstOrDefault(p => p.ClassID == classId);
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
    }
}
