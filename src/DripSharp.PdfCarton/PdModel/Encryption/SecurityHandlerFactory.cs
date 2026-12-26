// Mechanically translated from: org/apache/pdfbox/pdmodel/encryption/SecurityHandlerFactory.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Reflection;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.PdModel.Encryption;

public sealed class SecurityHandlerFactory {
    public static readonly SecurityHandlerFactory Instance;

    readonly IDictionary<string, Type> nameToHandler = JavaCompat.NewJavaDictionary<string, Type>();

    readonly IDictionary<Type, Type> policyToHandler = JavaCompat.NewJavaDictionary<Type, Type>();

    SecurityHandlerFactory() {
        RegisterHandler(
            StandardSecurityHandler.Filter,
            typeof(StandardSecurityHandler),
            typeof(StandardProtectionPolicy)
        );
        RegisterHandler(
            PublicKeySecurityHandler.Filter,
            typeof(PublicKeySecurityHandler),
            typeof(PublicKeyProtectionPolicy)
        );
    }

    public void RegisterHandler(string name, Type securityHandler, Type protectionPolicy) {
        if (JavaCompat.MapContainsKey(this.nameToHandler, name)) {
            throw new InvalidOperationException("The security handler name is already registered");
        }
        this.nameToHandler[name] = securityHandler;
        this.policyToHandler[protectionPolicy] = securityHandler;
    }

    public ISecurityHandler NewSecurityHandlerForPolicy(ProtectionPolicy policy) {
        var handlerClass = JavaCompat.MapGet(this.policyToHandler, ((object)policy).GetType());
        if (handlerClass == null) {
            return null;
        }
        var argsClasses = new Type[] { ((object)policy).GetType() };
        var args = new object[] { policy };
        return NewSecurityHandler(handlerClass, argsClasses, args);
    }

    public ISecurityHandler NewSecurityHandlerForFilter(string name) {
        var handlerClass = JavaCompat.MapGet(this.nameToHandler, name);
        if (handlerClass == null) {
            return null;
        }
        var argsClasses = new Type[] { };
        var args = new object[] { };
        return NewSecurityHandler(handlerClass, argsClasses, args);
    }

    ISecurityHandler NewSecurityHandler(Type handlerClass, Type[] argsClasses, object[] args) {
        try {
            var ctor = JavaCompat.ClassGetDeclaredConstructor(handlerClass, argsClasses);
            return JavaCompat.ConstructorInvoke<ISecurityHandler>(ctor, args);
        } catch (Exception e)
            when (e is MissingMethodException or MemberAccessException or TargetInvocationException
            ) {
            throw new Exception(null, e);
        }
    }

    static SecurityHandlerFactory() {
        Instance = new SecurityHandlerFactory();
    }
}
