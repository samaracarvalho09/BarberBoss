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

        public static string DATABASE_UNAVAILABLE
        {
            get
            {
                return ResourceManager.GetString("DATABASE_UNAVAILABLE", resourceCulture) ?? string.Empty;
            }
        }

        public static string INVALID_DATE_FORMAT
        {
            get
            {
                return ResourceManager.GetString("INVALID_DATE_FORMAT", resourceCulture) ?? string.Empty;
            }
        }

        public static string INVALID_FIELD_VALUE
        {
            get
            {
                return ResourceManager.GetString("INVALID_FIELD_VALUE", resourceCulture) ?? string.Empty;
            }
        }

        public static string INVALID_JSON_BODY
        {
            get
            {
                return ResourceManager.GetString("INVALID_JSON_BODY", resourceCulture) ?? string.Empty;
            }
        }

        public static string MIN_AMOUNT_GREATER_THAN_MAX_AMOUNT
        {
            get
            {
                return ResourceManager.GetString("MIN_AMOUNT_GREATER_THAN_MAX_AMOUNT", resourceCulture) ?? string.Empty;
            }
        }

        public static string METHOD_NOT_ALLOWED
        {
            get
            {
                return ResourceManager.GetString("METHOD_NOT_ALLOWED", resourceCulture) ?? string.Empty;
            }
        }

        public static string PAGE_MUST_BE_GREATER_THAN_ZERO
        {
            get
            {
                return ResourceManager.GetString("PAGE_MUST_BE_GREATER_THAN_ZERO", resourceCulture) ?? string.Empty;
            }
        }

        public static string PAGE_SIZE_OUT_OF_RANGE
        {
            get
            {
                return ResourceManager.GetString("PAGE_SIZE_OUT_OF_RANGE", resourceCulture) ?? string.Empty;
            }
        }

        public static string ROUTE_NOT_FOUND
        {
            get
            {
                return ResourceManager.GetString("ROUTE_NOT_FOUND", resourceCulture) ?? string.Empty;
            }
        }

        public static string START_DATE_AFTER_END_DATE
        {
            get
            {
                return ResourceManager.GetString("START_DATE_AFTER_END_DATE", resourceCulture) ?? string.Empty;
            }
        }

        public static string UNSUPPORTED_MEDIA_TYPE
        {
            get
            {
                return ResourceManager.GetString("UNSUPPORTED_MEDIA_TYPE", resourceCulture) ?? string.Empty;
            }
        }
    }
}
