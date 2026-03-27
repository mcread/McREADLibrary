using System;
using DevExpress.Xpo;

namespace Enterprise.Types.Generated.XPO.Genealogy
{

    public class Sibling : XPCustomObject
    {
        public Sibling()
            : base()
        {
            // This constructor is used when an object is loaded from a persistent storage.
            // Do not place any code here.
          
        }

        // Fields...
        private int _YearOfDeath;
        private int _YearOfBirth;
        private int _MotherSiblingId;
        private int _FatherSiblingId;
        private string _SiblingName;
        private int _SiblingOrder;
        private int _PersonId;
        private int _ParentSiblingId;
        private int _SiblingId;

        public int SiblingId
        {
            get
            {
                return _SiblingId;
            }
            set
            {
                SetPropertyValue("SiblingId", ref _SiblingId, value);
            }
        }
        
        public int ParentSiblingId
        {
            get
            {
                return _ParentSiblingId;
            }
            set
            {
                SetPropertyValue("ParentSiblingId", ref _ParentSiblingId, value);
            }
        }
        
        public int PersonId
        {
            get
            {
                return _PersonId;
            }
            set
            {
                SetPropertyValue("PersonId", ref _PersonId, value);
            }
        }
        
        public int SiblingOrder
        {
            get
            {
                return _SiblingOrder;
            }
            set
            {
                SetPropertyValue("SiblingOrder", ref _SiblingOrder, value);
            }
        }

        public string SiblingName
        {
            get
            {
                return _SiblingName;
            }
            set
            {
                SetPropertyValue("SiblingName", ref _SiblingName, value);
            }
        }

        public int FatherSiblingId
        {
            get
            {
                return _FatherSiblingId;
            }
            set
            {
                SetPropertyValue("FatherSiblingId", ref _FatherSiblingId, value);
            }
        }

        public int MotherSiblingId
        {
            get
            {
                return _MotherSiblingId;
            }
            set
            {
                SetPropertyValue("MotherSiblingId", ref _MotherSiblingId, value);
            }
        }

        public int YearOfBirth
        {
            get
            {

                return _YearOfBirth;
            }
            set
            {
                SetPropertyValue("YearOfBirth", ref _YearOfBirth, value);
            }
        }

        public int YearOfDeath
        {
            get
            {
                return _YearOfDeath;
            }
            set
            {
                SetPropertyValue("YearOfDeath", ref _YearOfDeath, value);
            }
        }

        public Sibling(Session session)
            : base(session)        
        {
            // This constructor is used when an object is loaded from a persistent storage.
            // Do not place any code here.
        }

        public override void AfterConstruction()
        {
            base.AfterConstruction();
            // Place here your initialization code.
        }
   
    
    
    
    
    }

}