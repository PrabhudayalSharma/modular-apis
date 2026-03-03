using App.Common.Attributes;
using App.Common.Interfaces;
using App.Common.Models;
using App.Core.Interfaces.Utilities;
using App.Core.Models.Utilities;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Infrastructure.Services.Utilities
{
    [TransientService]
    public class FormFieldsService : IFormFieldsService
    {
        private static readonly string FormTemplate
            = "            <div class=\"col-md-6\">" +
            Environment.NewLine + "                <mat-form-field class=\"w-100\">" +
            Environment.NewLine + "                    <mat-label>{{title}}</mat-label>" +
            Environment.NewLine + "                    {{control}}" +
            Environment.NewLine + "                    <mat-error matErrorMessages></mat-error>" +
            Environment.NewLine + "                </mat-form-field>" +
            Environment.NewLine + "            </div>";

        private readonly IDapperContext _dapperContext;

        public FormFieldsService(IDapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public AppResponse<List<string>> GetMasterFormFields(string tableSchema, string tableName)
        {
            return GetFormFields(_dapperContext.CreateMasterConnection(), "[dbo].[usp_utilGetFormFields]", tableSchema, tableName);
        }

        public AppResponse<List<string>> GetOrgFormFields(string tableSchema, string tableName)
        {
            return GetFormFields(_dapperContext.CreateOrganizationConnection(), "[dbo].[usp_utilGetFormFields]", tableSchema, tableName);
        }

        public string GenerateMasterUIComponents(FormFieldRequestDto request)
        {
            return GenerateUIComponents(request.Tables, request.BaseDirectoryPath, GetMasterFormFields);
        }

        public string GenerateOrgUIComponents(FormFieldRequestDto request)
        {
            return GenerateUIComponents(request.Tables, request.BaseDirectoryPath, GetOrgFormFields);
        }

        private static AppResponse<List<string>> GetFormFields(IDbConnection dbConnection, string procedureName, string tableSchema, string tableName)
        {
            var dbParams = new
            {
                table_schema = tableSchema,
                table_name = tableName,
            };

            var formFields = dbConnection.Query<FormFieldDto>
            (
                procedureName,
                dbParams,
                commandType: CommandType.StoredProcedure
            ).AsList();

            if (formFields.Count == 0)
                return AppResponse.Success(new List<string>());

            var interfacScripts = new List<string>();
            var controlScripts = new List<string>();

            var firstRecord = formFields[0];
            var secondRecord = formFields.Count > 1 ? formFields[1] : formFields[0];

            interfacScripts.Add("export interface " + firstRecord.InterfaceName + " {");

            foreach (var formField in formFields)
            {
                interfacScripts.Add($"    {formField.InterfaceProperty}");

                if (formField.ORDINAL_POSITION == 1)
                    continue;

                var field = FormTemplate.Replace("{{control}}", formField.PLACE_CONTROL);
                field = field.Replace("{{title}}", GetFieldName(formField.COLUMN_NAME));
                field = field.Replace("{{field}}", formField.DisplayColumn);
                controlScripts.Add(field);
            }

            interfacScripts.Add("}");

            var displayedColumns = formFields
                .Skip(1)
                .Select(x => x.DisplayColumn)
                .ToList();

            var items = new List<string>
            {
                string.Join(Environment.NewLine, interfacScripts),
                GetService(tableName),
                GetComponentTs(tableName, firstRecord.DisplayColumn, formFields.Select(x => x.FormControl).ToList()),
                GetComponentHtml(tableName, controlScripts),
                GetListComponentTs(tableName, secondRecord.COLUMN_NAME, firstRecord.DisplayColumn, displayedColumns),
                GetListComponentHtml(tableName, displayedColumns),
            };

            return AppResponse.Success(items);
        }

        private static string GetFieldName(string fieldName)
        {
            var sbFieldName = new StringBuilder();

            for (int x = 0; x < fieldName.Length; x++)
            {
                var isCapital = (fieldName[x] != fieldName[x].ToString().ToLower()[0]);
                var isPrevCapital = false;

                if (x > 0)
                    isPrevCapital = (fieldName[x - 1] != fieldName[x - 1].ToString().ToLower()[0]);

                sbFieldName.Append((isCapital && !isPrevCapital) ? (" " + fieldName[x]) : fieldName[x]);
            }

            return sbFieldName
                .ToString()
                .TrimStart();
        }

        private static string GetTitle(string columnName)
        {
            var sbFieldName = new StringBuilder();
            sbFieldName.Append(columnName[0].ToString().ToUpper());

            for (int x = 1; x < columnName.Length; x++)
            {
                var isCapital = (columnName[x] != columnName[x].ToString().ToLower()[0]);
                var isPrevCapital = (columnName[x - 1] != columnName[x - 1].ToString().ToLower()[0]);
                sbFieldName.Append((isCapital && !isPrevCapital) ? (" " + columnName[x]) : columnName[x]);
            }

            return sbFieldName
                .ToString()
                .TrimStart();
        }

        private static string GetService(string tableName)
        {
            var dtoName = $"I{tableName}Dto";

            var lines = new List<string>
            {
                "import { Injectable } from \"@angular/core\";",
                "import { GenericApiService, IPageFilterDto } from \"@core-services\";",
                "import { Observable } from \"rxjs\";",
                "",
                "import { " + dtoName + " } from \"../models\";",
                "",
                "@Injectable({",
                "    providedIn: 'root',",
                "})",
                "export class " + tableName + "Service {",
                "    constructor(private readonly _genericApiService: GenericApiService) { }",
                "",
                "    add" + tableName + "<T>(model: " + dtoName + "): Observable<T> {",
                "        return this._genericApiService.post<T>('api/" + tableName + "/Add" + tableName + "', model);",
                "    }",
                "",
                "    update" + tableName + "<T>(model: " + dtoName + "): Observable<T> {",
                "        return this._genericApiService.post<T>('api/" + tableName + "/Update" + tableName + "', model);",
                "    }",
                "",
                "    get" + tableName + "List<T>(model: IPageFilterDto): Observable<T> {",
                "        return this._genericApiService.post<T>('api/" + tableName + "/Get" + tableName + "List', model);",
                "    }",
                "",
                "    get" + tableName + "ById<T>(id: any): Observable<T> {",
                "        return this._genericApiService.get<T>(`api/" + tableName + "/Get" + tableName + "ById/${id}`);",
                "    }",
                "",
                "    delete" + tableName + "<T>(id: any): Observable<T> {",
                "        return this._genericApiService.post<T>(`api/" + tableName + "/Delete" + tableName + "/${id}`, null);",
                "    }",
                "}",
            };

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetComponentTs(string tableName, string pkPropertyName, List<string> formFields)
        {
            var filePrefix = GetFilePrefix(tableName);
            var camelCaseName = GetCamelCaseName(tableName);
            var title = GetFieldName(tableName);
            var dtoName = $"I{tableName}Dto";

            var lines = new List<string>
            {
                "import { Component, Inject, OnDestroy, OnInit, Optional } from '@angular/core';",
                "import { AbstractControl, FormBuilder, FormControl, FormGroup, ValidatorFn, Validators } from '@angular/forms';",
                "import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';",
                "",
                "import { IAppResponseDto, SubSinkService, ToastMessageService } from '@core-services';",
                "",
                "import { " + tableName + "Service } from '../../services';",
                "import { " + dtoName + " } from '../../models';",
                "",
                "@Component({",
                "  selector: 'app-" + filePrefix + "-add-update',",
                "  templateUrl: './" + filePrefix + "-add-update.component.html',",
                "  styleUrl: './" + filePrefix + "-add-update.component.scss'",
                "})",
                "export class " + tableName + "AddUpdateComponent implements OnInit, OnDestroy {",
                "  private readonly subSink: SubSinkService = new SubSinkService();",
                "  isEditMode: boolean = false;",
                "  " + camelCaseName + "Form!: FormGroup;",
                "  isSaving: boolean = false;",
                "",
                "  constructor(",
                "    @Optional() @Inject(MAT_DIALOG_DATA) private readonly _inputData: " + dtoName + " | null | undefined,",
                "    private readonly _formBuilder: FormBuilder,",
                "    private readonly _" + camelCaseName + "Service: " + tableName + "Service,",
                "    private readonly _toastMessageService: ToastMessageService,",
                "    private readonly _dialogRef: MatDialogRef<" + tableName + "AddUpdateComponent>,",
                "  ) { }",
                "",
                "  ngOnInit() {",
                "    this.create" + tableName + "Form();",
                "",
                "    if (this._inputData && ((this._inputData." + pkPropertyName + " || 0) > 0))",
                "      this.isEditMode = true;",
                "",
                "    if (this._inputData)",
                "      this.patch" + tableName + "Form(this._inputData);",
                "  }",
                "",
                "  ngOnDestroy(): void {",
                "    this.subSink.unsubscribe();",
                "  }",
                "",
                "  onSubmitEvent(): void {",
                "    if (this." + camelCaseName + "Form.invalid)",
                "      return;",
                "",
                "    const " + camelCaseName + ": " + dtoName + " = this.getDataUsing" + tableName + "Form();",
                "",
                "    let request = this._" + camelCaseName + "Service",
                "      .add" + tableName + "<IAppResponseDto>(" + camelCaseName + ");",
                "",
                "    if ((" + camelCaseName + "." + pkPropertyName + " || 0) > 0)",
                "      request = this._" + camelCaseName + "Service",
                "        .update" + tableName + "<IAppResponseDto>(" + camelCaseName + ");",
                "",
                "        this.isSaving = true;",
                "        this.subSink.sink = request",
                "            .subscribe({",
                "                next: (response: IAppResponseDto) => {",
                "                    this.isSaving = false;",
                "",
                "                    if (!response.isSuccess) {",
                "                        this._toastMessageService.add({",
                "                            summary: 'Wanring',",
                "                            detail: response.message,",
                "                            severity: 'warning'",
                "                        });",
                "",
                "                        return;",
                "                    }",
                "",
                "                    this._toastMessageService.add({",
                "                        summary: 'Success',",
                "                        detail: response.message || '" + title + " saved successfully.',",
                "                        severity: 'success'",
                "                    });",
                "",
                "                    this._dialogRef.close(\"success\");",
                "                },",
                "                error: err => {",
                "                    this.isSaving = false;",
                "                }",
                "            });",
                "    }",
                "",
                "  onCloseEvent(): void {",
                "    this._dialogRef.close();",
                "  }",
                "",
                "  private getDataUsing" + tableName + "Form(): " + dtoName + " {",
                "    const " + camelCaseName + ": " + dtoName + " = this." + camelCaseName + "Form.getRawValue();",
                "    return " + camelCaseName + ";",
                "  }",
                "",
                "  private patch" + tableName + "Form(" + camelCaseName + ": " + dtoName + ") {",
                "    this." + camelCaseName + "Form.patchValue(" + camelCaseName + ");",
                "  }",
                "",
                "  private create" + tableName + "Form() {",
                "    this." + camelCaseName + "Form = this._formBuilder.group({",
            };

            foreach (var item in formFields)
                lines.Add("      " + item);

            lines.Add("    });");
            lines.Add("  }");
            lines.Add("}");
            lines.Add("");

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetComponentHtml(string tableName, List<string> formControls)
        {
            var camelCaseName = GetCamelCaseName(tableName);
            var title = GetFieldName(tableName);

            var lines = new List<string>
            {
                "<h2 mat-dialog-title>{{(isEditMode ? 'Update': 'Add')}} " + title + "</h2>",
                "<form [formGroup]=\"" + camelCaseName + "Form\" (ngSubmit)=\"onSubmitEvent()\">",
                "    <mat-dialog-content>",
                "        <div class=\"row\">",
            };

            foreach (var item in formControls)
                lines.Add(item);

            lines.Add("        </div>");
            lines.Add("    </mat-dialog-content>");
            lines.Add("    <mat-dialog-actions>");
            lines.Add("        <button type=\"submit\" mat-flat-button color=\"primary\" [disabled]=\"!" + camelCaseName + "Form.valid || isSaving\">");
            lines.Add("            <mat-icon *ngIf=\"isSaving\">");
            lines.Add("                <mat-spinner color=\"warn\" [diameter]=\"15\"></mat-spinner>");
            lines.Add("            </mat-icon>");
            lines.Add("            {{(isEditMode ? 'Update' : 'Save')}}");
            lines.Add("        </button>");
            lines.Add("        <button type=\"button\" mat-flat-button color=\"warn\" (click)=\"onCloseEvent()\">");
            lines.Add("            Cancel");
            lines.Add("        </button>");
            lines.Add("    </mat-dialog-actions>");
            lines.Add("</form>");

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetListComponentTs(string tableName, string defaultSortName, string primaryKeyName, List<string> displayedColumns)
        {
            var filePrefix = GetFilePrefix(tableName);
            var camelCaseName = GetCamelCaseName(tableName);
            var title = GetFieldName(tableName);
            var dtoName = $"I{tableName}Dto";

            var lines = new List<string>
            {
                "import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';",
                "import { FormControl } from '@angular/forms';",
                "import { Router } from '@angular/router';",
                "import { MatTableDataSource } from '@angular/material/table';",
                "import { MatSort, Sort } from '@angular/material/sort';",
                "import { MatDialog, MatDialogRef } from '@angular/material/dialog';",
                "import { MatPaginator, PageEvent } from '@angular/material/paginator';",
                "",
                "import { debounceTime } from 'rxjs';",
                "",
                "import {",
                "  DataSecurityService,",
                "  IAppResponseDataDto,",
                "  IAppResponseDto,",
                "  IPageFilterDto,",
                "  IPagedResultDto,",
                "  PaginationService,",
                "  SubSinkService,",
                "  ToastMessageService",
                "} from '@core-services';",
                "",
                "import { ConfirmDialogComponent } from '../../../shared-components/components';",
                "",
                "import { " + tableName + "Service } from '../../services';",
                "import { " + dtoName + " } from '../../models';",
                "import { " + tableName + "AddUpdateComponent } from '../" + filePrefix + "-add-update/" + filePrefix + "-add-update.component';",
                "",
                "@Component({",
                "  selector: 'app-" + filePrefix + "-list',",
                "  templateUrl: './" + filePrefix + "-list.component.html',",
                "  styleUrl: './" + filePrefix + "-list.component.scss'",
                "})",
                "export class " + tableName + "ListComponent implements OnInit, OnDestroy {",
                "  @ViewChild('paginator', { static: true }) paginator!: MatPaginator;",
                "  @ViewChild('" + camelCaseName + "Sort', { static: true }) " + camelCaseName + "Sort = new MatSort();",
                "",
                "  readonly subSink: SubSinkService = new SubSinkService();",
                "  displayedColumns: string[] = [];",
                "  dataSource = new MatTableDataSource<" + dtoName + ">();",
                "",
                "  pageSizeOptions!: number[];",
                "  pageFilter!: IPageFilterDto;",
                "  paggedResult!: IPagedResultDto<" + dtoName + ">;",
                "  searchTextControl: FormControl = new FormControl();",
                "",
                "  constructor(",
                "    private readonly _router: Router,",
                "    private readonly _paginationService: PaginationService,",
                "    private readonly _dataSecurityService: DataSecurityService,",
                "    private readonly _toastMessageService: ToastMessageService,",
                "    private readonly _matDialog: MatDialog,",
                "    private readonly _" + camelCaseName + "Service: " + tableName + "Service,",
                "  ) {",
                "    this.pageSizeOptions = this._paginationService.getDefaultPageOptions();",
                "    this.pageFilter = this._paginationService.getDefaultPageFilter('" + defaultSortName + "');",
                "    this.paggedResult = this._paginationService.getDefaultPagedResultObject();",
                "  }",
                "",
                "  ngOnInit(): void {",
                "    this.setDisplayedColumns();",
                "    this.setupSearchTextControl();",
                "  }",
                "",
                "  ngOnDestroy(): void {",
                "    this.subSink.unsubscribe();",
                "  }",
                "",
                "  pageChangeEvent(event: PageEvent) {",
                "    this.pageFilter.pageNumber = event.pageIndex + 1;",
                "    this.pageFilter.pageSize = event.pageSize;",
                "    this.get" + tableName + "List(this.pageFilter);",
                "  }",
                "",
                "  onSortChangeEvent(sortState: Sort) {",
                "    this.pageFilter.sortColumn = sortState.active || '" + defaultSortName + "';",
                "    this.pageFilter.sortOrder = sortState.direction || 'asc';",
                "    this.get" + tableName + "List(this.pageFilter);",
                "  }",
                "",
                "  openAddDialog() {",
                "    this.openAddUpdateDialog(null);",
                "  }",
                "",
                "  openEditDialog(" + camelCaseName + ": " + dtoName + ") {",
                "    this.openAddUpdateDialog(" + camelCaseName + ");",
                "  }",
                "",
                "  viewRecord(" + camelCaseName + ": " + dtoName + ") {",
                "    const encryptedId = this._dataSecurityService.getEncrypted((" + camelCaseName + "." + primaryKeyName + " || 0).toString());",
                "    //this._router.navigate(['/', 'module-path', 'page-path', encryptedId]);",
                "  }",
                "",
                "  delete" + tableName + "(" + camelCaseName + ": " + dtoName + ") {",
                "    const " + primaryKeyName + " = " + camelCaseName + "." + primaryKeyName + " || 0;",
                "",
                "    const data = {",
                "      title: 'Are you sure?',",
                "      content: 'Are you sure you wish to delete this " + title + "?'",
                "    };",
                "",
                "    const ref: MatDialogRef<ConfirmDialogComponent> = this._matDialog",
                "      .open(ConfirmDialogComponent, { data: data });",
                "",
                "    this.subSink.sink = ref.afterClosed()",
                "      .subscribe((isYes: boolean) => {",
                "        if (!isYes || !(" + primaryKeyName + " > 0))",
                "          return;",
                "",
                "        this.performDelete(" + primaryKeyName + ");",
                "      });",
                "  }",
                "",
                "  private openAddUpdateDialog(" + camelCaseName + ": " + dtoName + " | null | undefined) {",
                "    const ref: MatDialogRef<" + tableName + "AddUpdateComponent> = this._matDialog",
                "      .open(" + tableName + "AddUpdateComponent, {",
                "        data: " + camelCaseName + ",",
                "        width: '500px',",
                "      });",
                "",
                "    this.subSink.sink = ref.afterClosed()",
                "      .subscribe((response: string) => {",
                "        if (response === 'success') {",
                "          this.get" + tableName + "List(this.pageFilter);",
                "        }",
                "      });",
                "  }",
                "",
                "  private performDelete(" + primaryKeyName + ": number) {",
                "    this.subSink.sink = this._" + camelCaseName + "Service",
                "      .delete" + tableName + "<IAppResponseDataDto<" + dtoName + ">>(" + primaryKeyName + ")",
                "      .subscribe(response => {",
                "        if (!response.isSuccess) {",
                "          this._toastMessageService.add({",
                "            summary: 'Wanring',",
                "            detail: response.message,",
                "            severity: 'warning'",
                "          });",
                "",
                "          return;",
                "        }",
                "",
                "        this._toastMessageService.add({",
                "          summary: 'Success',",
                "          detail: response.message || '" + title + " deleted successfully.',",
                "          severity: 'success'",
                "        });",
                "",
                "        this.get" + tableName + "List(this.pageFilter);",
                "      });",
                "  }",
                "",
                "  private setupSearchTextControl() {",
                "    this.subSink.sink = this.searchTextControl",
                "      .valueChanges",
                "      .pipe(debounceTime(500))",
                "      .subscribe(x => {",
                "        this.get" + tableName + "List(this.pageFilter);",
                "      });",
                "  }",
                "",
                "  private setDisplayedColumns() {",
                "    this.displayedColumns = ['" + string.Join("', '", displayedColumns) + "', 'actions'];",
                "  }",
                "",
                "  /**",
                "   * the function setupSearchTextControl();",
                "   * already calling this.get" + tableName + "List(this.pageFilter); function",
                "   * so not included in function call in ngOnInit function",
                "   */",
                "  private get" + tableName + "List(request: IPageFilterDto) {",
                "    this.subSink.sink = this._" + camelCaseName + "Service",
                "      .get" + tableName + "List<IPagedResultDto<" + dtoName + ">>(request)",
                "      .subscribe(data => {",
                "        this.paggedResult = data;",
                "        this.dataSource.data = data.records;",
                "      });",
                "  }",
                "}",
            };

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetListComponentHtml(string tableName, List<string> displayedColumns)
        {
            var camelCaseName = GetCamelCaseName(tableName);
            var title = GetFieldName(tableName);

            var lines = new List<string>
            {
                "<div class=\"row\">",
                "    <div class=\"col-md-12\">",
                "        <h4>" + title + "</h4>",
                "    </div>",
                "</div>",
                "",
                "<div class=\"row\">",
                "    <div class=\"col-md-12 text-end\">",
                "        <mat-form-field>",
                "            <input matInput [(ngModel)]=\"pageFilter.searchText\" [formControl]=\"searchTextControl\"",
                "                placeholder=\"Please search here\">",
                "        </mat-form-field>",
                "        <button type=\"button\" mat-flat-button (click)=\"openAddDialog()\">",
                "            Add " + title,
                "        </button>",
                "    </div>",
                "</div>",
                "",
                "<div class=\"row\">",
                "    <div class=\"col-md-12\">",
                "        <table mat-table [dataSource]=\"dataSource\" matSort #" + camelCaseName + "Sort=\"matSort\"",
                "            (matSortChange)=\"onSortChangeEvent($event)\">",
            };

            foreach (var displayedColumn in displayedColumns)
            {
                lines.Add("            <ng-container matColumnDef=\"" + displayedColumn + "\">");
                lines.Add("                <th mat-header-cell *matHeaderCellDef mat-sort-header>" + GetTitle(displayedColumn) + "</th>");
                lines.Add("                <td mat-cell *matCellDef=\"let element\">{{element." + displayedColumn + "}}</td>");
                lines.Add("            </ng-container>");
                lines.Add("");
            }

            lines.Add("            <ng-container matColumnDef=\"actions\">");
            lines.Add("                <th mat-header-cell *matHeaderCellDef>Actions</th>");
            lines.Add("                <td mat-cell *matCellDef=\"let element\">");
            lines.Add("                    <button mat-icon-button color=\"primary\" (click)=\"openEditDialog(element)\" aria-label=\"Edit\">");
            lines.Add("                        <mat-icon>edit</mat-icon>");
            lines.Add("                    </button>");
            lines.Add("                    <button mat-icon-button color=\"warn\" (click)=\"delete" + tableName + "(element)\" aria-label=\"Delete\">");
            lines.Add("                        <mat-icon>delete</mat-icon>");
            lines.Add("                    </button>");
            lines.Add("                </td>");
            lines.Add("            </ng-container>");
            lines.Add("");
            lines.Add("            <tr mat-header-row *matHeaderRowDef=\"displayedColumns\"></tr>");
            lines.Add("            <tr mat-row *matRowDef=\"let row; columns: displayedColumns;\"></tr>");
            lines.Add("        </table>");
            lines.Add("");
            lines.Add("        <mat-paginator #paginator (page)=\"pageChangeEvent($event)\" [pageSize]=\"pageFilter.pageSize\"");
            lines.Add("            [pageIndex]=\"(pageFilter.pageNumber - 1)\" [length]=\"paggedResult.totalRecords\"");
            lines.Add("            [pageSizeOptions]=\"pageSizeOptions\" showFirstLastButtons>");
            lines.Add("        </mat-paginator>");
            lines.Add("    </div>");
            lines.Add("</div>");

            return string.Join(Environment.NewLine, lines);
        }

        private static string GetCamelCaseName(string filedName)
        {
            if (string.IsNullOrWhiteSpace(filedName))
                return string.Empty;

            return $"{filedName[0].ToString().ToLower()}{filedName.Substring(1, filedName.Length - 1)}";
        }

        private static string GetFilePrefix(string tableName)
        {
            var sbFieldName = new StringBuilder();

            for (int x = 0; x < tableName.Length; x++)
            {
                var isCapital = (x > 0) && (tableName[x] != tableName[x].ToString().ToLower()[0]);
                var isPrevCapital = false;

                if (x > 0)
                    isPrevCapital = (tableName[x - 1] != tableName[x - 1].ToString().ToLower()[0]);

                sbFieldName.Append((isCapital && !isPrevCapital) ? ("-" + tableName[x]) : tableName[x]);
            }

            return sbFieldName
                .ToString()
                .TrimStart()
                .ToLower();
        }

        private static string GenerateUIComponents(List<TableAndSchemaDto> requests, string baseDirectoryPath, Func<string, string, AppResponse<List<string>>> getFormFields)
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.Combine(baseDirectoryPath, "Models"));
            System.IO.Directory.CreateDirectory(System.IO.Path.Combine(baseDirectoryPath, "Services"));
            System.IO.Directory.CreateDirectory(System.IO.Path.Combine(baseDirectoryPath, "Components"));

            var interfaceIndexList = new List<string>();
            var serviceIndexList = new List<string>();
            var componentIndexList = new List<string>();
            var componentInportsList = new List<string>();

            foreach (var item in requests)
            {
                var filePrefix = GetFilePrefix(item.TableName);

                interfaceIndexList.Add("export { I" + item.TableName + "Dto } from './" + filePrefix + "';");
                serviceIndexList.Add("export { " + item.TableName + "Service } from './" + filePrefix + ".service';");
                componentIndexList.Add("export { " + item.TableName + "AddUpdateComponent } from './" + filePrefix + "-add-update/" + filePrefix + "-add-update.component';");
                componentIndexList.Add("export { " + item.TableName + "ListComponent } from './" + filePrefix + "-list/" + filePrefix + "-list.component';");
                componentInportsList.Add($"{item.TableName}AddUpdateComponent,");
                componentInportsList.Add($"{item.TableName}ListComponent,");

                var data = getFormFields(item.TableSchema, item.TableName)
                    .Data;

                if (data.Count == 0)
                    continue;

                var interfaceFile = System.IO.Path.Combine(baseDirectoryPath, "Models", $"{filePrefix}.ts");
                var servicePath = System.IO.Path.Combine(baseDirectoryPath, "Services", $"{filePrefix}.service.ts");
                var addUpdateComponentDirectoryPath = System.IO.Path.Combine(baseDirectoryPath, "Components", $"{filePrefix}-add-update");
                var listComponentDirectoryPath = System.IO.Path.Combine(baseDirectoryPath, "Components", $"{filePrefix}-list");

                System.IO.Directory.CreateDirectory(addUpdateComponentDirectoryPath);
                System.IO.Directory.CreateDirectory(listComponentDirectoryPath);

                var addUpdateComponentTsPath = System.IO.Path.Combine(addUpdateComponentDirectoryPath, $"{filePrefix}-add-update.component.ts");
                var addUpdateComponentHtmlPath = System.IO.Path.Combine(addUpdateComponentDirectoryPath, $"{filePrefix}-add-update.component.html");
                var addUpdateComponentScssPath = System.IO.Path.Combine(addUpdateComponentDirectoryPath, $"{filePrefix}-add-update.component.scss");
                var addUpdateComponentSpecPath = System.IO.Path.Combine(addUpdateComponentDirectoryPath, $"{filePrefix}-add-update.component.spec.ts");

                var listComponentTsPath = System.IO.Path.Combine(listComponentDirectoryPath, $"{filePrefix}-list.component.ts");
                var listComponentHtmlPath = System.IO.Path.Combine(listComponentDirectoryPath, $"{filePrefix}-list.component.html");
                var listComponentScssPath = System.IO.Path.Combine(listComponentDirectoryPath, $"{filePrefix}-list.component.scss");
                var listComponentSpecPath = System.IO.Path.Combine(listComponentDirectoryPath, $"{filePrefix}-list.component.spec.ts");

                System.IO.File.WriteAllText(interfaceFile, data[0], System.Text.Encoding.UTF8);
                System.IO.File.WriteAllText(servicePath, data[1], System.Text.Encoding.UTF8);

                System.IO.File.WriteAllText(addUpdateComponentTsPath, data[2], System.Text.Encoding.UTF8);
                System.IO.File.WriteAllText(addUpdateComponentHtmlPath, data[3], System.Text.Encoding.UTF8);
                System.IO.File.WriteAllText(addUpdateComponentScssPath, string.Empty, System.Text.Encoding.UTF8);
                System.IO.File.WriteAllText(addUpdateComponentSpecPath, string.Empty, System.Text.Encoding.UTF8);

                System.IO.File.WriteAllText(listComponentTsPath, data[4], System.Text.Encoding.UTF8);
                System.IO.File.WriteAllText(listComponentHtmlPath, data[5], System.Text.Encoding.UTF8);
                System.IO.File.WriteAllText(listComponentScssPath, string.Empty, System.Text.Encoding.UTF8);
                System.IO.File.WriteAllText(listComponentSpecPath, string.Empty, System.Text.Encoding.UTF8);
            }

            var interfaceIndexFile = System.IO.Path.Combine(baseDirectoryPath, "Models", "index.ts");
            var serviceIndexFile = System.IO.Path.Combine(baseDirectoryPath, "Services", "index.ts");
            var componentIndexFile = System.IO.Path.Combine(baseDirectoryPath, "Components", "index.ts");

            System.IO.File.WriteAllLines(interfaceIndexFile, interfaceIndexList);
            System.IO.File.WriteAllLines(serviceIndexFile, serviceIndexList);
            System.IO.File.WriteAllLines(componentIndexFile, componentIndexList);

            return string.Join(Environment.NewLine, componentInportsList);
        }
    }
}
