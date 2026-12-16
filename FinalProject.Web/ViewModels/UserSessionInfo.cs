using FinalProject.Lib;

namespace FinalProject.Web.ViewModels;

public record UserSessionInfo(IEnumerable<UserInfo?>? Infos, Session? Session);
