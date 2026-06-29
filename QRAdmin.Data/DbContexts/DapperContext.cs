using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using QRAdmin.Common.Common;
using QRAdmin.Common.Constents;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace QRAdmin.Data.DbContexts
{
    public class DapperContext
    {
        public DapperContext(IConfiguration configuration)
        {
            ConnectionString = configuration.GetSection(Constents.ConnectionString).Value!;

        }

        public string ConnectionString { get; internal set; }

        public IDbConnection Connection
        {
            get
            {
                return new SqlConnection(ConnectionString);
            }
        }
        public IDbConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }


        /// <summary>
        /// Add all properties of an object as input parameters.
        /// </summary>
        public void AddCommandOutputParameter<T>(
                DynamicParameters inputParam,
                object model) where T : class
            {
                if (model == null)
                    return;

            AddCommandOutputParameter(inputParam);
            PropertyInfo[] properties = typeof(T).GetProperties();

                foreach (var property in properties)
                {
                    var value = property.GetValue(model);

                    inputParam.Add(
                        property.Name,
                        value,
                        direction: ParameterDirection.Output);
                }
            }

            /// <summary>
            /// Add output parameters from dictionary.
            /// Key = Parameter Name
            /// Value = DbType
            /// </summary>
            public void AddCommandOutputParameter(
                DynamicParameters inputParam,
                IDictionary<string, DbType> extraOutputParam)
            {
                if (extraOutputParam == null)
                    return;
                AddCommandOutputParameter(inputParam);

                foreach (var param in extraOutputParam)
                {
                    inputParam.Add(
                        param.Key,
                        dbType: param.Value,
                        direction: ParameterDirection.Output);
                }
            }

            /// <summary>
            /// Example method for adding common output parameters.
            /// </summary>
            public void AddCommandOutputParameter(
                DynamicParameters dynamicParameter)
            {
                dynamicParameter.Add(
                    "@StatusCode",
                    dbType: DbType.Int32,
                    direction: ParameterDirection.Output);

                dynamicParameter.Add(
                    "@Message",
                    dbType: DbType.String,
                    size: 500,
                    direction: ParameterDirection.Output);

                dynamicParameter.Add(
                    "@IsSuccess",
                    dbType: DbType.Boolean,
                    direction: ParameterDirection.Output);
            }


            public ProcedureStatus GetProcedureStatus(
                                DynamicParameters parameters)
            {
                return new ProcedureStatus
                {
                    StatusCode = parameters.Get<int>("@StatusCode"),
                    Message = parameters.Get<string>("@Message"),
                    IsSuccess = parameters.Get<bool>("@IsSuccess")
                };
            }

        public T ReadOutput<T>(DynamicParameters parameters)where T : ProcedureStatus, new()
        {
            var output = new T();

            // Read default/common output parameters
           var defaulparam= GetProcedureStatus(parameters);

            output.StatusCode = defaulparam.StatusCode;
            output.Message = defaulparam.Message;
            output.IsSuccess = defaulparam.IsSuccess;

            // Read additional output parameters
            foreach (var prop in typeof(T).GetProperties())
            {
                if (prop.Name == nameof(ProcedureStatus.StatusCode) ||
                    prop.Name == nameof(ProcedureStatus.Message) ||
                    prop.Name == nameof(ProcedureStatus.IsSuccess))
                {
                    continue;
                }

                string paramName = "@" + prop.Name;

                if (parameters.ParameterNames.Contains(prop.Name) ||
                    parameters.ParameterNames.Contains(paramName))
                {
                    try
                    {
                        var value = parameters.Get<dynamic>(paramName);

                        if (value != null)
                        {
                            var targetType = Nullable.GetUnderlyingType(prop.PropertyType)
                                             ?? prop.PropertyType;

                            prop.SetValue(
                                output,
                                Convert.ChangeType(value, targetType));
                        }
                    }
                    catch
                    {
                        // Ignore missing/non-convertible parameters
                    }
                }
            }

            return output;
        }



    }
}
