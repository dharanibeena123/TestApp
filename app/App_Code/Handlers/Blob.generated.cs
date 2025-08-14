namespace MyCompany.Handlers
{


    public partial class BlobFactoryConfig : BlobFactory
    {

        public static void Initialize()
        {
            // register blob handlers
            RegisterHandler("UsersPicture", "\"\"", "\"Picture\"", new string[] {
                        "\"UserID\""}, "Users Picture", "Users", "Picture");
            RegisterHandler("UsersPhoto", "\"\"", "\"Photo\"", new string[] {
                        "\"UserID\""}, "Users Photo", "Users", "Photo");
        }
    }
}
