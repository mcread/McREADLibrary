using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.Xpo.Metadata.Helpers;
using System.Collections;

namespace Enterprise.Types
{
    public static class TypesHelper
    {
        public static Type[] AddXPOTypes(Type[] sourceTypes, Type[] persistentTypes)
        {
            foreach (Type type in persistentTypes)
            {
                sourceTypes = sourceTypes.Append(type);
            }
            // Array.Copy(persistentTypes, sourceTypes, persistentTypes.Length);
            return sourceTypes;
        }

        public static Type[] AddXPOType(Type[] sourceTypes, Type persistentType)
        {
            //foreach (Type type in persistentTypes)
            //{
                sourceTypes = sourceTypes.Append(persistentType);
           // }
            // Array.Copy(persistentTypes, sourceTypes, persistentTypes.Length);
            return sourceTypes;
        }

        public static T[] Append<T>(this T[] array, T item)
        {
            if (array == null)
            {
                return new T[] { item };
            }

            T[] result = new T[array.Length + 1];
            for (int i = 0; i < array.Length; i++)
            {
                result[i] = array[i];
            }

            result[array.Length] = item;
            return result;
        }

        public static string[] GetObjectProperties(Type objectType, Session session)
        {
            XPClassInfo classInfo = session.Dictionary.GetClassInfo(objectType);
            if (classInfo != null)
                return GetObjectProperties(classInfo, new ArrayList());
            return new string[] { };
        }
        public static string GetObjectPropertiesAsStringList(Type objectType, Session session)
        {
            string strFields = "";
            XPClassInfo classInfo = session.Dictionary.GetClassInfo(objectType);

            if (classInfo != null)
            {
               // GetObjectProperties(classInfo, new ArrayList());
                foreach (string item in GetObjectProperties(classInfo, new ArrayList()))
                {
                    if (strFields == "")
                        strFields += item.ToString();
                    else
                        strFields += ", " + item.ToString();
                }
            }
            return strFields;
        }
        public static string[] GetObjectProperties(XPClassInfo xpoInfo, ArrayList processed)
        {
            if (processed.Contains(xpoInfo)) return new string[] { };
            processed.Add(xpoInfo);
            ArrayList result = new ArrayList();
            foreach (XPMemberInfo m in xpoInfo.PersistentProperties)
                if (!(m is ServiceField) && m.IsPersistent)
                {
                    result.Add(m.Name);
                    if (m.ReferenceType != null)
                    {
                        string[] childProps = GetObjectProperties(m.ReferenceType, processed);
                        foreach (string child in childProps)
                            result.Add(string.Format("{0}.{1}", m.Name, child));
                    }
                }

            foreach (XPMemberInfo m in xpoInfo.CollectionProperties)
            {
                string[] childProps = GetObjectProperties(m.CollectionElementType, processed);
                foreach (string child in childProps)
                    result.Add(string.Format("{0}.{1}", m.Name, child));
            }
            return result.ToArray(typeof(string)) as string[];

        }
   
   
    
    }


}





