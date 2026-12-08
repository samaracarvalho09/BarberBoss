namespace BarberBoss.Exception
{
    using System;

    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]

    public class ResourceErrorMessages
    {
        private static global::System.Resources.ResourceManager? resourceMan;

        private static global::System.Globalization.CultureInfo? resourceCulture;

        [global::System.Diagnostics.CodeAnalysis.SuppressMessageAttribute("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
        internal ResourceErrorMessages()
        {
        }

        [global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Advanced)]
        public static global::System.Resources.ResourceManager ResourceManager
        {
            get
            {
                if (object.ReferenceEquals(resourceMan, null))
                {
                    global::System.Resources.ResourceManager temp = new global::System.Resources.ResourceManager("BarberBoss.Exception.ResourceErrorMessages", typeof(ResourceErrorMessages).Assembly);
                    resourceMan = temp;
                }
                return resourceMan;
            }
        }

        [global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Advanced)]
        public static global::System.Globalization.CultureInfo Culture
        {
            get
            {
                return resourceCulture;
            }
            set
            {
                resourceCulture = value;
            }
        }

        public static string BILLING_NOT_FOUND
        {
            get
            {
                return ResourceManager.GetString("BILLING_NOT_FOUND", resourceCulture) ?? string.Empty;
            }
        }

        public static string AMOUNT_MUST_BE_ZERO_OR_GREATER
        {
            get
            {
                return ResourceManager.GetString("AMOUNT_MUST_BE_ZERO_OR_GREATER", resourceCulture) ?? string.Empty;
            }
        }

        public static string BARBER_NAME_REQUIRED
        {
            get
            {
                return ResourceManager.GetString("BARBER_NAME_REQUIRED", resourceCulture) ?? string.Empty;
            }
        }

        public static string DATE_REQUIRED
        {
            get
            {
                return ResourceManager.GetString("DATE_REQUIRED", resourceCulture) ?? string.Empty;
            }
        }

        public static string PAYMENT_METHOD_INVALID
        {
            get
            {
                return ResourceManager.GetString("PAYMENT_METHOD_INVALID", resourceCulture) ?? string.Empty;
            }
        }

        public static string SERVICE_NAME_REQUIRED
        {
            get
            {
                return ResourceManager.GetString("SERVICE_NAME_REQUIRED", resourceCulture) ?? string.Empty;
            }
        }

        public static string STATUS_INVALID
        {
            get
            {
                return ResourceManager.GetString("STATUS_INVALID", resourceCulture) ?? string.Empty;
            }
        }

        public static string UNKNOWN_ERROR
        {
            get
            {
                return ResourceManager.GetString("UNKNOWN_ERROR", resourceCulture) ?? string.Empty;
            }
        }
    }
}
