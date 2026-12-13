using System;

namespace MvcSync.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class MvcModelAttribute : Attribute
    {
        private string _frontEndModelName {  get; set; }
        private string _frontEndModelFile {  get; set; }

        /// <summary>
        /// A custom attibute for denoting a data model to compare with front end models
        /// </summary>
        /// <param name="frontEndModelName">The name of the model/interface within the model file.</param>
        /// <param name="frontEndModelFile">The name of the file in which the model resides.</param>
        public MvcModelAttribute (string frontEndModelName, string frontEndModelFile)
        {
            _frontEndModelName = frontEndModelName;
            _frontEndModelFile = frontEndModelFile;
        }

        public virtual string FrontEndModelName { get { return _frontEndModelName; } }
        public virtual string FrontEndModelFile { get { return _frontEndModelFile; } }
    }
}
