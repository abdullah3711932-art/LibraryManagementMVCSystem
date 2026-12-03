namespace LibraryManagementMvc.ViewModels;
public record PaginationViewModel(int Page, int Pages, int Total, string? Search, string? Filter = null);
